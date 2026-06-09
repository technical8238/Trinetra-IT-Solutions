FROM node:22-alpine AS build
WORKDIR /src
COPY frontend/package*.json ./frontend/
WORKDIR /src/frontend
RUN npm install
COPY frontend .
RUN npm run build

FROM node:22-alpine AS runtime
WORKDIR /app
ENV NODE_ENV=production
COPY --from=build /src/frontend/dist/trinetra-enterprise-frontend/server ./
COPY --from=build /src/frontend/dist/trinetra-enterprise-frontend/browser ./browser
EXPOSE 4000
CMD ["node", "server.mjs"]
