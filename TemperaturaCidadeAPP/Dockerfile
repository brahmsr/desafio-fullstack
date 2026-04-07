# ── Estágio 1: Build ──────────────────────────────────────────
# VITE_API_URL vazio faz o Axios usar caminhos relativos (/api/...)
# O Nginx do estágio final faz o proxy para o serviço 'api'.
FROM node:22-alpine AS build

ARG VITE_API_URL=""
ENV VITE_API_URL=$VITE_API_URL

WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .
RUN npm run build-only

# ── Estágio 2: Produção (Nginx) ────────────────────────────────
FROM nginx:alpine AS final

COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
