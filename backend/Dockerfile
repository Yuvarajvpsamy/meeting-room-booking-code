FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY MeetingRoomBooking.Api.csproj ./
RUN dotnet restore MeetingRoomBooking.Api.csproj
COPY . .
RUN dotnet publish MeetingRoomBooking.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "MeetingRoomBooking.Api.dll"]
