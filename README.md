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

Талап: .NET 10 SDK. Репозиторийді жүктеп, түбіріне өтіңіз:

```powershell
git clone https://github.com/Beku6/csharp-week05-assignment.git
cd csharp-week05-assignment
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

## Өзін-өзі тексеру сұрақтары

Төмендегі сұрақтар PDF-дегі Identity тақырыбына сай 10 бақылау сұрағының мазмұнын түсіндіреді; нақты сұрақ мәтінін толық салыстыру туралы ескертпе `docs/REQUIREMENTS.md`, R-18 ішінде берілген.

1. **ASP.NET Core Identity не істейді?** — Пайдаланушы тіркелгісі, пароль хэштері, кіру, рөл және claim негізіндегі сәйкестендіру жүйесін береді.
2. **`IdentityUser` қандай деректі сақтайды?** — Идентификатор, username/email, пароль хэші, қауіпсіздік және lockout деректері сияқты аккаунт өрістері.
3. **Неге `ApplicationUser` қолданылды?** — Identity өрістерін сақтай отырып, тапсырмадағы `FirstName` және `LastName` профилін қосу үшін.
4. **`IdentityDbContext` міндеті қандай?** — Identity user, role, claim, login және token кестелерін EF Core арқылы картаға түсіреді.
5. **`UserManager` не үшін қажет?** — Пайдаланушыны қауіпсіз құру, өзгерту, тексеру және рөлге қосу операциялары үшін.
6. **`SignInManager` не үшін қажет?** — Парольмен кіру, cookie арқылы сессия бастау және шығу үшін.
7. **Пароль дерекқорда қалай сақталуы керек?** — Identity PasswordHasher жасаған хэшпен; ашық мәтін немесе өз қолымен әлсіз хэш қолданылмайды.
8. **`[Authorize]` пен `[Authorize(Roles = "Admin")]` айырмасы қандай?** — Біріншісі аутентификацияланған пайдаланушыны, екіншісі көрсетілген Admin рөлін талап етеді.
9. **Неліктен тіркелу формасы рөлді қабылдамайды?** — Пайдаланушы өзін Admin деп таңдай алмауы үшін; жаңа аккаунтқа сервер `Student` тағайындайды.
10. **Antiforgery токені нені қорғайды және қайда керек?** — Бөгде сайттан пайдаланушы атынан жалған POST жіберетін CSRF шабуылынан; деректі өзгертетін POST формалары токенді жіберіп, серверде тексертеді.
## Нәтиже және шектеулер

Серверлік функционал мен integration tests тексерілген. Codex ішкі браузері бет HTML-ін көрсетті, бірақ CSS/js asset-уудыг хоосон буцаасан тул бодит браузерийн дүрслэл, client-side script execution болон screenshot баримтыг баталгаажуулсан гэж үзэхгүй. PDF-д Week 04 custom `ValidationAttribute`/jQuery adapter шаардаагүй тул энэ ажлын custom validator шаардлага `N/A`; стандарт DataAnnotations болон Identity тексерулері қолданылады. Бұл тапсырмада custom client adapter жасалмады.

## Қорытынды

Жоба Identity арқылы пайдаланушыларды тіркеп/аутентификациялайды және серверде рөлмен шектейді. Қайта өндіруге болатын миграция, тест нұсқаулығы, талаптар матрицасы және GitHub Actions бірге берілген.


