# Тәуелсіз сапа шолуы

## Қаралған аймақтар

- Талап сәйкестігі: `docs/REQUIREMENTS.md`.
- Identity-дің серверлік саясаты, рөл бөлу, protected controllers, CSRF тексерістері және кіріс ViewModel validation қаралды.
- Integration tests: 5 сценарий өтіп шықты.

## Табылған және түзетілген мәселелер

- Алғашқы test assertions тым қатаңдығы/ақауы түзетіліп, кейінгі толық suite бес тесті өткізді.
- Admin-ді рольге қосу seed кезінде бұрын бар аккаунтты паролін тексермей promotion жасау қаупі болды; конфигурацияланған парольмен сәйкестендіру тексерісі қосылды, содан кейін Student рөлі алынады.
- Client-side DataAnnotations Unobtrusive validation кітапханалары жергілікті түрде қосылған, алайда автоматты браузер құралындағы static assets бос қайтарылғаны себепті олардың браузерде іске қосылғаны тәуелсіз расталмады.

## Шектеулер

- PDF талап еткен 4 скриншот жоқ; тек браузер DOM көрінісі алынған.
- PDF-тегі сұрақтардың толық мәтіні README-ге толық көшірілмеген. Identity туралы негізгі ұғымдар түсіндірілген.
- Release test өтті; таза Release build-ті бөлек орындау керек. Алғашқы сынақта сервер process `apphost.exe` lock туралы retry warning берді.
- Public репозиторий Beku6 аккаунтында ашылды, `main`-ге push жасалды; Actions run 46248566651 сәтті. Workflow қолданған checkout/setup-dotnet action-дары Node.js 20 deprecation annotation берді, CI жүйесі қазір оларды Node.js 24-пен жүргізді.

## Жеткізу

Нақты шектеулер мен мәртебе толық `docs/REQUIREMENTS.md` және `docs/TEST-RESULTS.md` ішінде көрсетілген.

