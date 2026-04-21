package main

import (
	"context"
	"errors"
	"fmt"
	"log/slog"
	"os"
	"os/signal"
	"syscall"
	"time"

	"github.com/gofiber/fiber/v2"
	"github.com/gofiber/fiber/v2/middleware/cors"
	"github.com/jackc/pgx/v5/pgxpool"

	"profile-service/internal/handler"
	"profile-service/internal/repository"
)

func main() {
	logger := slog.New(slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{Level: slog.LevelInfo}))

	dbURL := fmt.Sprintf(
		"postgres://%s:%s@%s:%s/%s?search_path=%s",
		getenv("DB_USER", "postgres"),
		getenv("DB_PASSWORD", "postgres"),
		getenv("DB_HOST", "localhost"),
		getenv("DB_PORT", "5432"),
		getenv("DB_NAME", "appdb"),
		getenv("DB_SCHEMA", "profile_db"),
	)

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()

	pool, err := waitForDB(ctx, dbURL, logger)
	if err != nil {
		logger.Error("db connection failed", "error", err)
		os.Exit(1)
	}
	defer pool.Close()

	repo := repository.New(pool)
	h := handler.New(repo, logger)

	app := fiber.New(fiber.Config{
		ReadTimeout:   60 * time.Second,
		WriteTimeout:  60 * time.Second,
		IdleTimeout:   120 * time.Second,
		BodyLimit:     10 * 1024 * 1024,
		ErrorHandler:  errorHandler(logger),
		AppName:       "profile-service",
		ReadBufferSize: 1 << 20,
	})

	app.Use(cors.New(cors.Config{
		AllowOrigins: "*",
		AllowMethods: "GET,POST,OPTIONS",
		AllowHeaders: "Content-Type",
	}))
	app.Use(requestLogger(logger))

	app.Get("/health", h.Health)
	app.Post("/api/profiles", h.CreateProfile)
	app.Get("/api/profiles/:id", h.GetProfile)

	port := getenv("SERVICE_PORT", "5002")

	go func() {
		logger.Info("profile-service starting", "port", port)
		if err := app.Listen(":" + port); err != nil {
			logger.Error("http server failed", "error", err)
			os.Exit(1)
		}
	}()

	sig := make(chan os.Signal, 1)
	signal.Notify(sig, syscall.SIGINT, syscall.SIGTERM)
	<-sig

	shutdownCtx, shutdownCancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer shutdownCancel()
	if err := app.ShutdownWithContext(shutdownCtx); err != nil {
		logger.Error("shutdown failed", "error", err)
	}
	logger.Info("profile-service stopped")
}

func waitForDB(ctx context.Context, url string, logger *slog.Logger) (*pgxpool.Pool, error) {
	const maxAttempts = 30
	var lastErr error
	for i := 1; i <= maxAttempts; i++ {
		pool, err := pgxpool.New(ctx, url)
		if err != nil {
			lastErr = err
			logger.Warn("db connect failed, retrying", "attempt", i, "error", err)
			time.Sleep(2 * time.Second)
			continue
		}
		if err := pool.Ping(ctx); err != nil {
			pool.Close()
			lastErr = err
			logger.Warn("db ping failed, retrying", "attempt", i, "error", err)
			time.Sleep(2 * time.Second)
			continue
		}
		logger.Info("db connected")
		return pool, nil
	}
	return nil, lastErr
}

func getenv(key, def string) string {
	if v := os.Getenv(key); v != "" {
		return v
	}
	return def
}

func requestLogger(logger *slog.Logger) fiber.Handler {
	return func(c *fiber.Ctx) error {
		start := time.Now()
		err := c.Next()
		logger.Info("req",
			"method", c.Method(),
			"path", c.Path(),
			"status", c.Response().StatusCode(),
			"duration_ms", time.Since(start).Milliseconds(),
		)
		return err
	}
}

func errorHandler(logger *slog.Logger) fiber.ErrorHandler {
	return func(c *fiber.Ctx, err error) error {
		code := fiber.StatusInternalServerError
		msg := "internal server error"
		var fe *fiber.Error
		if errors.As(err, &fe) {
			code = fe.Code
			msg = fe.Message
		} else {
			logger.Error("unhandled error", "error", err, "path", c.Path())
		}
		return c.Status(code).JSON(fiber.Map{"error": msg})
	}
}
