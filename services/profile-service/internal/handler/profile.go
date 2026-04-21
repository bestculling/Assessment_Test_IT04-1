package handler

import (
	"encoding/base64"
	"errors"
	"log/slog"
	"strings"

	"github.com/gofiber/fiber/v2"
	"github.com/jackc/pgx/v5"

	"profile-service/internal/model"
	"profile-service/internal/repository"
)

type Handler struct {
	repo   *repository.ProfileRepository
	logger *slog.Logger
}

func New(repo *repository.ProfileRepository, logger *slog.Logger) *Handler {
	return &Handler{repo: repo, logger: logger}
}

func (h *Handler) Health(c *fiber.Ctx) error {
	return c.JSON(fiber.Map{"status": "ok"})
}

func (h *Handler) CreateProfile(c *fiber.Ctx) error {
	var req model.CreateProfileRequest
	if err := c.BodyParser(&req); err != nil {
		return fiber.NewError(fiber.StatusBadRequest, "invalid json body")
	}
	if strings.TrimSpace(req.Base64Data) == "" {
		return fiber.NewError(fiber.StatusBadRequest, "base64Data is required")
	}

	raw := req.Base64Data
	if strings.HasPrefix(raw, "data:") {
		if idx := strings.Index(raw, ","); idx > 0 {
			raw = raw[idx+1:]
		}
	}
	if _, err := base64.StdEncoding.DecodeString(raw); err != nil {
		return fiber.NewError(fiber.StatusBadRequest, "invalid base64 data")
	}

	id, err := h.repo.Create(c.Context(), req)
	if err != nil {
		h.logger.Error("create profile failed", "error", err)
		return fiber.NewError(fiber.StatusInternalServerError, "failed to save profile")
	}
	return c.Status(fiber.StatusCreated).JSON(model.CreateProfileResponse{ID: id})
}

func (h *Handler) GetProfile(c *fiber.Ctx) error {
	id := c.Params("id")
	if id == "" {
		return fiber.NewError(fiber.StatusBadRequest, "id is required")
	}
	p, err := h.repo.Get(c.Context(), id)
	if err != nil {
		if errors.Is(err, pgx.ErrNoRows) {
			return fiber.NewError(fiber.StatusNotFound, "profile not found")
		}
		h.logger.Error("get profile failed", "error", err, "id", id)
		return fiber.NewError(fiber.StatusInternalServerError, "failed to get profile")
	}
	return c.JSON(p)
}
