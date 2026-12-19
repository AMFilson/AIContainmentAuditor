# File: Dockerfile
# Date: Dec 18th 2026
# Author: Andrew Filson Jr
# Desc: Multi-stage .NET 10 Dockerfile. Uses the .NET SDK to compile
#       the app, then copies only the finished runtime binaries into a much
#       smaller, non-root Linux runtime image to shrink our attack surface.


# BUILD:
# Pull Microsoft's official .NET 10 SDK image
# and name this temporary stage "build" so we can grab its compiled output in the Run stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Set /src as the working directory inside this build container, or create it if it doesnt exist.
WORKDIR /src

# Copy exclusively the .csproj file into /src first. By doing this before copying all our .cs files,
# docker can cache the next "dotnet restore" layer, this works so long as workingtree structure doesnt change
COPY AIContainmentAuditor.csproj ./

# Download and restore any NuGet dependencies defined in the .csproj file.
RUN dotnet restore

# Now copy the rest of the C# source code into /src except anything in the .dockerignore
COPY . ./

# Compile and publish anbuild into /app/publish.
# --no-restore skips re-downloading packages since we already restored them two lines up.
RUN dotnet publish AIContainmentAuditor.csproj -c Release -o /app/publish --no-restore

# RUN:
# Start a brand-new, clean image using Microsoft's slim .NET 10 runtime image.
# This image has NO C# compiler, NO SDK tools, and NO raw source code—only what's needed to run DLLs.
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime

# Set /app as the working directory where our published application binaries will live.
WORKDIR /app

# Pull ONLY the compiled output folder (/app/publish) from the build stage container into /app.
# Everything else from build (the bulky SDK and source files) gets thrown away.
COPY --from=build /app/publish .

# Switch from root (UID 0) to Microsoft's built-in non-root user ($APP_UID = 1654).
# That way even if someone runs this image without extra flags, it still avoids running as root by default.
# Allowing the principle of least privilege to apply
USER $APP_UID

# Tell Docker what command to execute when the container starts.
# Using the JSON array format ("exec form") lets any extra CLI flags passed to "docker run"
# (ex. --profile=cmmc-l1 --audience=public) get forwarded straight into Program.Main().
ENTRYPOINT ["dotnet", "AIContainmentAuditor.dll"]