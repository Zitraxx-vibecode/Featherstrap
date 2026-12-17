# Featherstrap

Независимый форк [Voidstrap](https://github.com) для **Windows 10/11 (x64)** с безопасной оптимизацией производительности Roblox, автоматическим подбором настроек под железо ПК и полной изоляцией данных.

## Основные возможности

* **Автоподбор настроек под железо (`Auto — Hardware Recommended`)**: автоматическое определение процессора, количества ядер, объёма ОЗУ, видеокарты и видеопамяти (`HardwareSnapshot`) с выбором оптимального профиля (`Performance`, `Balanced`, `Quality`).
* **Безопасные FastFlags**: строгая проверка по официальному списку разрешённых флагов Roblox (`allowlist`) и автоматическая фильтрация неразрешённых параметров при сохранении — без вмешательства в память, файлы клиента или защиту Roblox.
* **Полная изоляция**: собственные папки данных (`%LocalAppData%\Featherstrap`), ветки реестра и процессы без конфликтов и перехвата протоколов у установленного Voidstrap.

## Установка

1. Перейдите в раздел [Releases](https://github.com/Zitraxx-vibecode/Featherstrap/releases) и скачайте последнюю версию `Featherstrap.exe`.
2. Убедитесь, что установлен [.NET 10 Desktop Runtime (x64)](https://microsoft.com).
3. Запустите `Featherstrap.exe` и завершите установку.

## Сборка из исходного кода (Windows)

Требуется [.NET 10 SDK](https://microsoft.com) (версии `10.0.403` или новее).

```powershell
git clone --recurse-submodules -b featherstrap https://github.com/Zitraxx-vibecode/Featherstrap.git
cd Featherstrap
dotnet build Featherstrap.slnx -c Release
```

Если репозиторий уже склонирован без подмодулей, выполните:

```powershell
git submodule update --init --recursive
```

## Частые вопросы

<details>
<summary>Можно ли получить бан в Roblox за использование Featherstrap?</summary>

Нет. Featherstrap не модифицирует память, исполняемые файлы и систему защиты Roblox. Используются только официальные параметры запуска и проверенные FastFlags из разрешённого списка Roblox.
</details>

<details>
<summary>Почему антивирус может предупреждать при запуске?</summary>

Так как исполняемый файл не подписан платным сертификатом разработчика, Windows SmartScreen или сторонние антивирусы могут показывать стандартное предупреждение для новых программ. Вы всегда можете проверить исходный код и собрать программу самостоятельно.
</details>

## Благодарности и лицензии

Проект основан на исходном коде [Voidstrap](https://github.com), [Corestrap](https://github.com) и [Fishstrap](https://github.com).  
Распространяется с сохранением оригинальных лицензий (**GPL-3.0** / **MIT**, см. файл `LICENSE`).
