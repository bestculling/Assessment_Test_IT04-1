package model

import "time"

type Profile struct {
	ID         string    `json:"id"`
	Base64Data string    `json:"base64Data"`
	MimeType   string    `json:"mimeType,omitempty"`
	FileName   string    `json:"fileName,omitempty"`
	CreatedAt  time.Time `json:"createdAt"`
}

type CreateProfileRequest struct {
	Base64Data string `json:"base64Data"`
	MimeType   string `json:"mimeType,omitempty"`
	FileName   string `json:"fileName,omitempty"`
}

type CreateProfileResponse struct {
	ID string `json:"id"`
}
