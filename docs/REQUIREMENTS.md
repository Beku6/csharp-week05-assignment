# Талаптарға сәйкестік матрицасы

Негізгі дереккөз — берілген 5-апта PDF тапсырмасы. PDF тапсырмасындағы талаптар төменде міндетті және практикалық компоненттер бойынша топталды. `Complete` тек код пен орындалған автоматтандырылған тексеріс бар жерде қолданылды.

| ID | Талап | Дереккөз | Іске асыру | Тексеру | Мәртебе |
|---|---|---|---|---|---|
| R-01 | ASP.NET Core Identity, SQLite және EF Core қолдану | PDF, практикалық жұмыс | `Program.cs`, `ApplicationDbContext.cs`, `.csproj` | Release build, integration tests | Complete |
| R-02 | `ApplicationUser : IdentityUser` ішінде FirstName/LastName | PDF, практикалық жұмыс | `Models/ApplicationUser.cs` | Register test сақталатын профилді тексереді | Complete |
| R-03 | `IdentityDbContext<ApplicationUser>` және миграция | PDF, практикалық жұмыс | `Data/ApplicationDbContext.cs`, `Data/Migrations/*` | Test host schema және миграция | Complete |
| R-04 | Identity service, пароль саясаты, бірегей email | PDF, практикалық жұмыс | `Program.cs` | Register және duplicate email tests | Complete |
| R-05 | Admin және Student рөлдерін қайталап қауіпсіз seed ету | PDF, практикалық жұмыс | `Data/IdentitySeeder.cs` | App startup және role integration tests | Complete |
| R-06 | Тіркелу: Email, FirstName, LastName, Password, ConfirmPassword | PDF, практикалық жұмыс | `ViewModels/RegisterViewModel.cs`, Account view/controller | valid/invalid registration tests | Complete |
| R-07 | Тіркеу кезінде рөл бермей, әдепкі Student тағайындау | PDF, практикалық жұмыс | `AccountController.Register` | test DB-тегі Student рөлі | Complete |
| R-08 | Login/Logout-ты SignInManager орындау | PDF, практикалық жұмыс | `AccountController` | login/logout and cookie tests | Complete |
| R-09 | Admin студенттер тізімін көрсін және студентті жоя алсын | PDF, практикалық жұмыс | `AdminController`, Admin view | Admin list/delete integration test | Complete |
| R-10 | Student өзінің қорғалған бетін көре алады, Admin бетіне өте алмайды | PDF, практикалық жұмыс | `StudentController`, `AdminController` | authenticated Student authorization test | Complete |
| R-11 | Рұқсатсыз және авторизациясыз қолжетімділік тексерілсін | PDF, практикалық жұмыс | `[Authorize]` атрибуттары | anonymous redirect, Student forbidden tests | Complete |
| R-12 | POST/logout/delete antiforgery қорғанысы | PDF қауіпсіздік талабы | MVC antiforgery және Razor forms | forged delete forbidden, missing token 400 test | Complete |
| R-13 | Құпиясөз/құпияларды Git-ке қоспау | PDF қауіпсіздік талабы | User Secrets/env seeding, `.gitignore` | secret pattern/source inspection | Complete |
| R-14 | README: орнату, іске қосу, тәуелділіктер, нәтижелер | PDF, deliverables | `README.md` | setup commands aligned with project | Complete |
| R-15 | Тест нәтижесі және сапа шолуы | PDF, deliverables + user brief | `docs/TEST-RESULTS.md`, `docs/QUALITY-REVIEW.md` | Release test run | Complete |
| R-16 | Кемінде 4 нақты скриншот: тіркелу, кіру, Student шектеуі, Admin рұқсаты | PDF, deliverables | `docs/screenshots/01-registration.png` … `04-admin-permission.png` | Төрт скриншотты стильдері жүктелген браузерден түсіріп, файлдарды ашып тексеру | Complete |
| R-17 | Қорытындыда кездескен мәселе мен шешім | PDF, deliverables | `docs/QUALITY-REVIEW.md` | Жоба тәжірибесі құжатталған | Complete |
| R-18 | Бақылау сұрақтары мен жауаптары | PDF, өзіндік жұмыс | README ішіндегі 10 сұрақтың нақты мәтіні мен дұрыс жауап түсіндірмелері | PDF 4–5-беттерімен жолма-жол салыстыру | Complete |
| R-19 | GitHub Actions: restore, Release build, tests | User task brief | `.github/workflows/dotnet.yml` | Run 46256706219 — restore, Release build және tests passed for `268efbb` | Complete |
| R-20 | Public GitHub репозиторий және `main` push | User task brief | `https://github.com/Beku6/csharp-week05-assignment` | Owner Beku6, public, default branch `main`; commit `268efbb` Beku6 атынан жіберілді | Complete |
| R-21 | Previous Week04 custom validation-ті Week05-ке порттау | User task brief, scope caveat | PDF бұл аптада custom validation сұрамайды; standard DataAnnotations қолданылды | Задание сәйкестігі | N/A |
| R-22 | Custom ValidationAttribute + client adapter browser acceptance gate | User task brief | Week05 PDF талаптарының ішінде кастом ереже жоқ | N/A; осы жобаға қатысты емес | N/A |
