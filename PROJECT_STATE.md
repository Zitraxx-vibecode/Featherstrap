# Featherstrap — состояние проекта

Этап: базовый аудит и подготовка форка
Выполнено:
- Клон с подмодулями собран и запущен на Windows.
- Release-сборка успешна; есть предупреждения WPF-задач.
- Начат переход на отдельные пути Featherstrap в Paths.cs.
- RobloxFastFlagAllowlist.IsAllowed теперь запрещает флаги, отсутствующие в allowlist.

Осталось:
- Проверить изменения и изоляцию пользовательских данных.
- Ребрендинг приложения, ресурсов, идентификаторов и ссылок.
- Аудит фактически используемых FastFlags; профили только из подтверждённых настроек.
- Определение оборудования, интерфейс, тесты, документация и CI.
- Release-публикация и измерения производительности.

Решения:
- Сохранять текущие .NET/WPF и архитектуру проекта.
- Не менять память, файлы и защиту Roblox.
- Не считать неподтверждённые FastFlags рабочими.
- Не переносить и не удалять данные Voidstrap.

Проблемы:
- Проект пока использует пространство имён Voidstrap.
- Ребрендинг путей требует проверки миграции и всех жёстко заданных путей.
- voidpacer пропускается параметром VoidstrapAllowMissingPacer=true.

Сборка:
- dotnet build Voidstrap.sln -c Release -p:VoidstrapAllowMissingPacer=true — успешно, 0 ошибок.
- Запуск оригинального лаунчера проверен.
- Полная Featherstrap-сборка/публикация ещё не проверена.
базовая Release-сборка успешна; проверены отдельные пути и установочные идентификаторы
временно отключена автопроверка и установка обновлений в GithubUpdater.cs до появления собственного репозитория
Windows Release-сборка успешна; протоколы Roblox не регистрируются и не удаляются Featherstrap.
актуальный статус разработки.

# Featherstrap — Состояние проекта

**Дата обновления:** 16 декабря 2026  
**Ветка:** `featherstrap`  
**Стек:** C# / .NET 10 WPF (Windows 10/11 x64), форк Voidstrap (лицензия и авторство оригинала сохранены)

## Выполнено
- **Изоляция брендинга и данных:**
  - Переведены пути (`Paths.cs`, `WindowsPlatformHost.cs`, `InstallRecord.cs`), реестр (`WindowsRegistry.cs`), идентификаторы установщика и ярлыки (`Installer.cs`, `InstallLocationResolver.cs`, `App.xaml.cs`), а также мьютекс запуска (`Bootstrapper.cs`) на `Featherstrap`.
  - Отключена регистрация и удаление системных URL-протоколов Roblox (`roblox-player`, `roblox-studio`, `voidstrap`) в `Installer.cs`, `InstallLocationResolver.cs`, `App.xaml.cs` и `Bootstrapper.cs`, чтобы не перехватывать настройки Voidstrap.
  - Временно отключено автообновление (`GithubUpdater.UpdatesEnabled = false`) до создания собственного репозитория.
- **Определение железа (`HardwareSnapshot`):**
  - В `CpuInfo.cs` добавлено кэшируемое определение модели процессора и числа физических ядер на Windows (`Win32_Processor`).
  - В `GpuInventory.cs` добавлено чтение объёма видеопамяти (`DedicatedVideoMemory` через DXGI).
  - Создан `HardwareSnapshot.cs` (CPU, физические/логические ядра, ОЗУ через `GlobalMemoryStatusEx`, основной GPU и VRAM).
- **Безопасные FastFlags и профили оптимизации:**
  - `RobloxFastFlagAllowlist.IsAllowed` исправлен так, чтобы отклонять отсутствующие в официальном allowlist флаги.
  - В `FastFlagManager.Save()` добавлена фильтрация через `RobloxFastFlagAllowlist` при сохранении `ClientAppSettings.json`.
  - Реализованы проверяемые профили `Featherstrap Performance`, `Featherstrap Balanced`, `Featherstrap Quality` и автоподбор `Auto (Hardware Recommended)` по `HardwareSnapshot` (`ProfileMode.cs`, `FastFlagManager.cs`, `FastFlagsPage.xaml`, `FastFlagsPage.xaml.cs`).
- **Сборка:**
  - Release-сборка `Voidstrap.csproj` (`Featherstrap.dll`) проходит с **0 ошибок**.

## Следующие шаги
1. Аудит второй partial-части `Bootstrapper` (`StartRoblox`, `ApplyModifications`) и `RobloxProcessOptimizer.cs` — проверка, что оптимизации затрагивают только приоритеты/аффинити процесса и разрешённые настройки без вмешательства в память, клиентские файлы или защиту Roblox.
2. Поиск оставшихся ссылок на старые URL/репозитории Voidstrap (после появления репозитория Featherstrap).
3. Тестовый запуск `Featherstrap.exe` рядом с установленным Voidstrap для проверки полной изоляции данных и протоколов.

--- a/PROJECT_STATE.md
+++ b/PROJECT_STATE.md
@@ -17,12 +17,14 @@
 - **Безопасные FastFlags и профили оптимизации:**
   - `RobloxFastFlagAllowlist.IsAllowed` исправлен так, чтобы отклонять отсутствующие в официальном allowlist флаги.
   - В `FastFlagManager.Save()` добавлена фильтрация через `RobloxFastFlagAllowlist` при сохранении `ClientAppSettings.json`.
   - Реализованы проверяемые профили `Featherstrap Performance`, `Featherstrap Balanced`, `Featherstrap Quality` и автоподбор `Auto (Hardware Recommended)` по `HardwareSnapshot` (`ProfileMode.cs`, `FastFlagManager.cs`, `FastFlagsPage.xaml`, `FastFlagsPage.xaml.cs`).
+- **Аудит безопасности запуска и процессов:**
+  - Проверены `RobloxProcessOptimizer.cs` и все partial-файлы `Bootstrapper` (управление только приоритетами/аффинити/памятью процесса без вмешательства в память клиента и античит).
+  - В `Bootstrapper` отключено переименование клиента в `eurotrucks2.exe` (с автовосстановлением `RobloxPlayerBeta.exe`), а запись `EstimatedSize` переведена на `Uninstall\Featherstrap`.
 - **Сборка:**
   - Release-сборка `Voidstrap.csproj` (`Featherstrap.dll`) проходит с **0 ошибок**.
 
 ## Следующие шаги
-1. Аудит второй partial-части `Bootstrapper` (`StartRoblox`, `ApplyModifications`) и `RobloxProcessOptimizer.cs` — проверка, что оптимизации затрагивают только приоритеты/аффинити процесса и разрешённые настройки без вмешательства в память, клиентские файлы или защиту Roblox.
-2. Поиск оставшихся ссылок на старые URL/репозитории Voidstrap (после появления репозитория Featherstrap).
-3. Тестовый запуск `Featherstrap.exe` рядом с установленным Voidstrap для проверки полной изоляции данных и протоколов.
+1. Тестовый запуск `Featherstrap.exe` (с флагом `-settings` или обычным запуском) для проверки изоляции папок, реестра и профилей `HardwareSnapshot`.
+2. Скрыть в UI-настройках неактуальный переключатель `RenameClientToEuroTrucks2`.
+3. Поиск и замена оставшихся URL/репозиториев Voidstrap после создания репозитория Featherstrap.

@'
# Featherstrap — Состояние проекта

## Статус
- Базовая Release-сборка (`win-x64`) успешна (0 ошибок).
- Ветка: `featherstrap`.

## Выполненные этапы
1. **Изоляция данных, путей и протоколов**:
   - Пути (`Paths.cs`, `WindowsPlatformHost.cs`, `InstallRecord.cs`), реестр (`WindowsRegistry.cs`), установщик и ярлыки (`Installer.cs`, `InstallLocationResolver.cs`, `App.xaml.cs`), мьютекс (`Bootstrapper.cs`) переведены на `Featherstrap`.
   - Отключена регистрация/сброс URL-протоколов Roblox (`roblox-player`, `roblox-studio`, `voidstrap`), чтобы не затрагивать установленный Voidstrap.
   - Исправлены ссылки на сборку `/Featherstrap;component/` в XAML и ресурсах, обновлены иконки, `Branding.DefaultName = "Featherstrap"` и локализация (`Resources\Strings*.resx`) с сохранением лицензий и авторства оригинала.
   - Автообновление временно отключено (`GithubUpdater.UpdatesEnabled = false`) до создания собственного репозитория.

2. **HardwareSnapshot и безопасные FastFlags**:
   - Добавлен `HardwareSnapshot` (CPU и физические/логические ядра через `Win32_Processor`, ОЗУ через `GlobalMemoryStatusEx`, основной GPU и VRAM через DXGI).
   - Исправлен `RobloxFastFlagAllowlist.IsAllowed` и добавлена автоматическая фильтрация неразрешённых флагов при сохранении в `FastFlagManager.Save()`.
   - Добавлены профили оптимизации `Performance`, `Balanced`, `Quality` и автоподбор `Auto (Hardware Recommended)` на вкладке «Настройки FastFlag».

3. **Аудит безопасности**:
   - Отключено переименование клиента в `eurotrucks2.exe` с автовосстановлением `RobloxPlayerBeta.exe`.

## Следующие шаги
- Создать собственный репозиторий Featherstrap на GitHub.
- Заменить оставшиеся URL репозитория/сайта/API Voidstrap в `App.xaml.cs` и подключить `GithubUpdater`.
'@ | Set-Content "PROJECT_STATE.md" -Encoding UTF8

