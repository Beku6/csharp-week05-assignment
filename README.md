# Week 05 — ASP.NET Core Identity

ASP.NET Core MVC тапсырмасы: тіркелу, жүйеге кіру, рөлге негізделген рұқсаттар және Identity деректерін дерекқорда сақтау.

## Мақсаты

ASP.NET Core Identity арқылы қауіпсіз аккаунт өмірлік циклін құру, `Student` және `Admin` рөлдерін қолданып рұқсаттарды серверде тексеру және формаларды CSRF пен жарамсыз енгізуден қорғау.

## Теориялық негіз

- `IdentityUser` пайдаланушы идентификаторы, email, пароль хэші, құлыптау және қауіпсіздік stamp сияқты Identity өрістерін береді. `ApplicationUser` оған `FirstName` пен `LastName` қосады.
- `IdentityDbContext<ApplicationUser>` Identity кестелерін Entity Framework Core арқылы сақтайды. Миграциялар дерекқор схемасын қайталанатын түрде жасайды.
- `UserManager<ApplicationUser>` пайдаланушыны құру, тексеру және рөлге қосу операцияларын орындайды.
- `SignInManager<ApplicationUser>` пароль арқылы кіруді және шығуды басқарады; парольді өзіміз тексермейміз және ашық мәтінде сақтамаймыз.
- `[Authorize]` кіруді, `[Authorize(Roles = "Admin")]` нақты рөлді талап етеді. UI-де батырманы жасыру серверлік авторизацияның орнына жүрмейді.
- POST формаларда antiforgery токені пайдаланылады. Тіркелген жаңа пайдаланушыға рөл форма өрісінен емес, сервер жағында `Student` беріледі.

## Технологиялар

.NET 10 SDK, ASP.NET Core MVC/Razor, ASP.NET Core Identity, EF Core, SQLite, xUnit, `WebApplicationFactory`, GitHub Actions.

## Құрылым

- `src/Week05.Identity.Web/Controllers` — аккаунт, басты бет, студент және Admin endpoint-тері.
- `Data` — Identity контексті, миграция және қайталанбайтын рөл/алғашқы Admin seeding.
- `Models` / `ViewModels` — Identity пайдаланушысы және экранға арналған input models.
- `Views`, `wwwroot` — қазақша интерфейс, Bootstrap, жергілікті client-side DataAnnotations validation.
- `tests/Week05.Identity.Tests` — MVC integration tests; әр тестке SQLite in-memory база.
- `docs/REQUIREMENTS.md` — PDF-нээс гаргасан талаптар және дәлелдеме матрицасы.

## Функционал

- Email, аты-жөні және парольмен тіркелу; қайталама email мен әлсіз пароль Identity серверлік ережелерімен қабылданбайды.
- Тіркеуден кейін `Student` рөлін сервер тағайындайды; login, қауіпсіз local redirect және POST logout.
- Student өзінің қорғалған бетіне кіреді, бірақ Admin беті мен жою endpoint-іне кіре алмайды.
- Admin студенттер тізімін қарайды және Student аккаунтын POST + antiforgery арқылы жояды; Admin аккаунты жойылмайды.
- Рөлдер бірінші қосылғанда idempotent түрде құрылады. Қосымша Admin бастапқы аккаунты тек User Secrets/environment арқылы орнатылады.

## Орнату және іске қосу

Талап: .NET 10 SDK. Репозиторий түбірінен:

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update --project src/Week05.Identity.Web
dotnet run --project src/Week05.Identity.Web
```

Қолданба SQLite файлын автоматты миграциялайды. Жергілікті мекенжайды `dotnet run` нәтижесінен ашыңыз. Алғашқы Admin қажет болса, development User Secrets орнатыңыз (құпиясөзді командалық тарихқа жазбай, қауіпсіз енгізіңіз):

```powershell
dotnet user-secrets init --project src/Week05.Identity.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@example.com" --project src/Week05.Identity.Web
dotnet user-secrets set "SeedAdmin:Password" "<өзгертіңіз>" --project src/Week05.Identity.Web
```

Seeding тек екі мән де берілгенде жүреді. Қолданыстағы аккаунтты Admin ету кезінде оның конфигурацияланған паролі тексеріледі. Нақты құпиясөзді репозиторийге қоспаңыз.

## Тестілеу

```powershell
dotnet test --configuration Release
```

Integration tests уақытша SQLite in-memory базасын қолданып, тіркелу, валидтеу, қайталанатын email, рөлдік рұқсат, жою және CSRF мінез-құлқын тексереді. Нәтиже `docs/TEST-RESULTS.md` ішінде.

## Өздік жұмыс және бақылау сұрақтары

PDF-тегі теориялық сұрақтар мен практикалық жұмыстың түйіні `docs/REQUIREMENTS.md` матрицасында қамтылған. Негізгі ой: пайдаланушы мәліметін кеңейту үшін `ApplicationUser`; Identity кестелері үшін `IdentityDbContext`; тіркелу/рөл үшін `UserManager`; кіру/шығу үшін `SignInManager`; рөлдік шектеу үшін `[Authorize(Roles = ...)]` қолданылады. Парольді hand-written SQL-мен не ашық мәтін ретінде сақтау қауіпсіз емес.

## Нәтиже және шектеулер

Серверлік функционал мен integration tests тексерілген. Codex ішкі браузері бет HTML-ін көрсетті, бірақ CSS/js asset-уудыг хоосон буцаасан тул бодит браузерийн дүрслэл, client-side script execution болон screenshot баримтыг баталгаажуулсан гэж үзэхгүй. PDF-д Week 04 custom `ValidationAttribute`/jQuery adapter шаардаагүй тул энэ ажлын custom validator шаардлага `N/A`; стандарт DataAnnotations болон Identity тексерулері қолданылады. Бұл тапсырмада custom client adapter жасалмады.

## Қорытынды

Жоба Identity арқылы пайдаланушыларды тіркеп/аутентификациялайды және серверде рөлмен шектейді. Қайта өндіруге болатын миграция, тест нұсқаулығы, талаптар матрицасы және GitHub Actions бірге берілген.
