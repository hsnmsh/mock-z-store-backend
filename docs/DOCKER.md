Docker guide for MockZStore.StoreManagmentApi
=============================================

This document explains how to build and run a Docker image for the Store Management API.

Prerequisites
-------------
- Docker Desktop (or another Docker runtime)
- .NET 10 SDK (for building locally without Docker)

Build image
-----------
From the repository root (where this README lives), run:

- docker build -f src/Apps/MockZStore.StoreManagmentApi/Dockerfile -t mockzstore/storemanagmentapi:latest .

Notes:
- The Dockerfile copies the entire repository into the image so that ProjectReference resolution works.
- Use --build-arg CONFIGURATION=Release to change configuration if needed.

Run container
-------------
- docker run -it --rm -p 8080:80 --name storeapi mockzstore/storemanagmentapi:latest

The API will be available at http://localhost:8080

Development tips
----------------
- To reduce image size in CI, consider creating a repository layout that only copies needed projects into the Docker build context or use a build pipeline to publish artifacts then build a smaller runtime image.
- For production, sign and scan images and pin base image digests.
