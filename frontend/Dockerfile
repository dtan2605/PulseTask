ARG VITE_REACT_APP_API_BASE_URL=

FROM node:22-alpine AS build
WORKDIR /app

COPY package.json ./
RUN npm install

COPY . ./
RUN VITE_REACT_APP_API_BASE_URL=$VITE_REACT_APP_API_BASE_URL npm run build

FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/ /usr/share/nginx/html/
