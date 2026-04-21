package repository

import (
	"context"

	"github.com/jackc/pgx/v5/pgxpool"

	"profile-service/internal/model"
)

type ProfileRepository struct {
	pool *pgxpool.Pool
}

func New(pool *pgxpool.Pool) *ProfileRepository {
	return &ProfileRepository{pool: pool}
}

func (r *ProfileRepository) Create(ctx context.Context, req model.CreateProfileRequest) (string, error) {
	var id string
	err := r.pool.QueryRow(ctx,
		`INSERT INTO profile_db.profiles (base64_data, mime_type, file_name)
		 VALUES ($1, $2, $3)
		 RETURNING id`,
		req.Base64Data, nullable(req.MimeType), nullable(req.FileName),
	).Scan(&id)
	return id, err
}

func (r *ProfileRepository) Get(ctx context.Context, id string) (*model.Profile, error) {
	var p model.Profile
	var mime, name *string
	err := r.pool.QueryRow(ctx,
		`SELECT id, base64_data, mime_type, file_name, created_at
		 FROM profile_db.profiles
		 WHERE id = $1`,
		id,
	).Scan(&p.ID, &p.Base64Data, &mime, &name, &p.CreatedAt)
	if err != nil {
		return nil, err
	}
	if mime != nil {
		p.MimeType = *mime
	}
	if name != nil {
		p.FileName = *name
	}
	return &p, nil
}

func nullable(s string) any {
	if s == "" {
		return nil
	}
	return s
}
