# ArtsFestivalManager

## Descriere scurta

ArtsFestivalManager este o aplicatie web full-stack pentru administrarea unui festival de arte. Platforma acopera programul festivalului, locatii, scene, artisti, sponsori, abonamente, rezervari si acces pe roluri pentru utilizatori, organizatori si administratori.

Stack tehnic:

- Backend: ASP.NET Core Web API, .NET 8, Entity Framework Core, ASP.NET Core Identity, JWT Bearer, Serilog, Swagger/OpenAPI.
- Frontend: Angular standalone components, Angular Router, HttpClient, reactive forms, guards si interceptori.
- Baza de date: PostgreSQL prin Npgsql EF Core Provider.
- Testare: xUnit pentru backend si Angular/Vitest pentru frontend.
- Deploy: Docker Compose cu servicii separate pentru PostgreSQL, API si frontend static servit prin nginx.

Structura proiectului:

- `ArtsFestivalManager/` - backend ASP.NET Core Web API.
- `ArtsFestivalManager.Tests/` - teste xUnit pentru regulile din service layer.
- `frontend/` - aplicatia Angular.
- `docker-compose.yml` - stack PostgreSQL + API + frontend.
- `.env.example` - sablon pentru variabile locale sau de productie.

### Capturi ecran Frontend

| Home (Light Mode) | Events (Dark Mode) |
|:---:|:---:|
| ![Home Light](docs/screenshots_readme/frontend/home_top_of_the_page_light_mode.png) | ![Events Dark](docs/screenshots_readme/frontend/home_events_dark_mode.png) |

| Event Details (EN) | User Profile |
|:---:|:---:|
| ![Details](docs/screenshots_readme/frontend/details_route_dark_mode_english.png) | ![Profile](docs/screenshots_readme/frontend/user_logged_myAccount_route.png) |

| Login Form | Register Form |
|:---:|:---:|
| ![Login](docs/screenshots_readme/frontend/login_form.png) | ![Register](docs/screenshots_readme/frontend/register_form.png) |

| Admin Dashboard | Admin New Event |
|:---:|:---:|
| ![Admin Dashboard](docs/screenshots_readme/frontend/admin_logged_dashboard_route.png) | ![Admin Event](docs/screenshots_readme/frontend/admin_logged_newevent.png) |

### Capturi ecran Backend (API & Swagger)

| Swagger UI Overview | Successful Auth JWT (200 OK) |
|:---:|:---:|
| ![Swagger Overview](docs/screenshots_readme/backend/swagger_fullpage.png) | ![Auth Response](docs/screenshots_readme/backend/swagger_responses_200.png) |

## Pasi de rulare

### Backend local

Din radacina proiectului `artsfestivalmanager`:

```powershell
dotnet restore .\ArtsFestivalManager.sln
dotnet build .\ArtsFestivalManager.sln
dotnet test .\ArtsFestivalManager.sln
dotnet run --project .\ArtsFestivalManager\ArtsFestivalManager.csproj --launch-profile http
```

API-ul ruleaza implicit pe `http://localhost:5258`, iar Swagger este disponibil la:

```text
http://localhost:5258/swagger
```

Pentru o baza de date locala diferita, seteaza connection string-ul prin variabila de mediu:

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=artsfestivalmanager;Username=postgres;Password=PAROLA_LOCALA"
```

### Frontend local

```powershell
cd frontend
npm install
npm run build
npm start
```

Aplicatia Angular ruleaza pe:

```text
http://localhost:4200
```

In development, frontend-ul foloseste API-ul de la `http://localhost:5258`. In production, foloseste ruta relativa `/api`.

### Docker local

```powershell
copy .env.example .env
docker network create studlab_net
docker compose --profile local up -d --build
```

Frontend-ul local expus prin profilul `local` este disponibil la:

```text
http://localhost:8080
```

Pentru oprire:

```powershell
docker compose --profile local down
```

### Utilizatori seed

Conturile seed sunt create automat la pornirea backend-ului:

- `admin@artsfestival.local` / `Admin@123`
- `organizer@artsfestival.local` / `Organizer@123`
- `user@artsfestival.local` / `User@123`

Aceste conturi sunt pentru rulare locala si demonstratie. Pentru productie, parolele reale si cheia JWT se seteaza prin `.env` sau variabile de mediu, nu in cod.
