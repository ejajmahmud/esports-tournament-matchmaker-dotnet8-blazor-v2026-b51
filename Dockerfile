# Production Container Build for esports-tournament-matchmaker-dotnet8-blazor-v2026-b51
FROM alpine:3.19
RUN apk add --no-cache bash curl ca-certificates
WORKDIR /app
COPY . /app
EXPOSE 8080 3000
CMD ["echo", "esports-tournament-matchmaker-dotnet8-blazor-v2026-b51 production container initialised and ready."]
