FROM golang:1.26.1-alpine AS builder
WORKDIR /app
COPY go.mod go.sum ./
RUN go mod download
COPY . .
RUN CGO_ENABLED=0 GOOS=linux go build -ldflags="-s -w" -o profile-service .

FROM alpine:3.19
RUN apk --no-cache add ca-certificates && adduser -D -u 10001 app
WORKDIR /app
COPY --from=builder /app/profile-service .
USER app
EXPOSE 5002
ENTRYPOINT ["./profile-service"]
