# Тест нәтижесі

## Автоматтандырылған

- `dotnet test tests/Week05.Identity.Tests/Week05.Identity.Tests.csproj -c Release` — 5/5 өтті, 0 қате.
- Қамту: тіркелу/Student рөлі; қате және әлсіз дерек; қайталанатын email; anonymous/Student/Admin маршрут авторизациясы; CSRF; Admin delete.
- Тесттер `WebApplicationFactory` және тест тусындағы SQLite in-memory провайдерін пайдаланады.

## Құрастыру

- `dotnet restore` — орындалды.
- `dotnet build --configuration Release --no-restore` — сәтті, 0 warning, 0 error. Алдыңғы test run кезінде server process `apphost.exe` ұстап тұрып retry warning тудырған; сервер тоқтатылған соң бөлек таза build жасалды.

## Браузер

- Codex in-app браузерінде тіркелу бетінің нақты DOM және өрістері оқылды.
- CSS/JS статикалық файлдарын browser bridge бос файл етіп ашты; сондықтан стильді тексеру, JavaScript-ті браузерде растау және 4 талап етілген скриншотты алу орындалмады.
- Серверден static assets алуға HTTP 200/жин хэмжээ байсныг ажигласан; browser bridge render талаасаа хязгаарлалттай.

GitHub CI run 46248566651 — restore/build/test барлығы өтті. Репозиторий PUBLIC: `https://github.com/Beku6/csharp-week05-assignment`, `main` branch. Commit author: `Beku6 <153624399+Beku6@users.noreply.github.com>`. GitHub Actions қанағаттанарлық, бірақ action Node.js 20-дан Node.js 24-ке күштеп ауысқан деген deprecation annotation берді.

