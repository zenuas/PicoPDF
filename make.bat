@setlocal enabledelayedexpansion
@set PREVPROMPT=%PROMPT%
@prompt $E[1A
@set MAKE=make.bat
@set PROJ=PicoPDF
@echo on

@if "%~1" == "" (set TARGET=build
) else (set TARGET=%1 && shift)
:__ARGS_APPEND
@if "%~1" neq "" (set "ARGS=%ARGS% %1" && shift && goto :__ARGS_APPEND)

@call :%TARGET% %ARGS%
@prompt %PREVPROMPT%
@exit /b %ERRORLEVEL%

:build
	dotnet build --nologo -v q --clp:NoSummary -c Release %PROJ%.slnx %*
	@exit /b %ERRORLEVEL%

:clean
	dotnet clean --nologo -v q %PROJ%.slnx %*
	@exit /b %ERRORLEVEL%

:distclean
	@call :clean
	@for /F %%i in ('powershell -c Select-Xml -Path %PROJ%.slnx -XPath "//Solution/Project | ForEach-Object {$_.Node.Path}"') do @(
		echo rmdir /S /Q %%~dpibin
		rmdir /S /Q %%~dpibin 2>nul
		echo rmdir /S /Q %%~dpiobj
		rmdir /S /Q %%~dpiobj 2>nul
	)
	@exit /b %ERRORLEVEL%

:release
	@call :setenv VERSION_FILE "powershell -Command Get-Date -Format yyyyMMdd"
	git archive HEAD --output=%PROJ%-%VERSION_FILE%.zip
	
	dotnet publish src --nologo -v q --clp:NoSummary -c Release -o .tmp %*
	powershell -NoProfile $ProgressPreference = 'SilentlyContinue' ; Compress-Archive -Force -Path .tmp\*, README.md, LICENSE -DestinationPath %PROJ%-lib-%VERSION_FILE%.zip
	rmdir /S /Q .tmp 2>nul
	
	@exit /b %ERRORLEVEL%

:test
	dotnet test --nologo -v q -c Release %PROJ%.slnx %*
	@exit /b %ERRORLEVEL%

:test-all
	mkdir test-case\out 2> nul
	dotnet run --project test-all --no-launch-profile -c Release -- create ^
		--output-directory test-case/out ^
		--register-system-font false ^
		--register-user-font test-case/font ^
		%*
	@exit /b %ERRORLEVEL%

:run
	dotnet run --project test-all --no-launch-profile -c Release -- %*
	@exit /b %ERRORLEVEL%

:sample
	dotnet run --project test-all --no-launch-profile -c Release            -- create --work-directory docs/sample --register-user-font docs/sample --output-directory docs/sample --debug false --contents-deflate true --cmap-deflate true
	dotnet run --project test-all --no-launch-profile -c Release --no-build -- font-export --font docs/sample/NotoSansJP-Regular.ttf    -o docs/sample/subset-ttf.ttf abc
	dotnet run --project test-all --no-launch-profile -c Release --no-build -- font-export --font docs/sample/NotoSansCJK-Regular.ttc,0 -o docs/sample/subset-cff.otf abc
	dotnet run --project test-all --no-launch-profile -c Release --no-build -- manual-args --font docs/sample/NotoSansJP-Regular.ttf    -o docs/sample/subset-ttf.pdf TTF-subset
	dotnet run --project test-all --no-launch-profile -c Release --no-build -- manual-args --font docs/sample/NotoSansCJK-Regular.ttc,0 -o docs/sample/subset-cff.pdf CFF-subset
	dotnet run --project test-all --no-launch-profile -c Release --no-build -- encrypt --work-directory docs/sample
	@exit /b %ERRORLEVEL%

:bench
	dotnet run --project bench --no-launch-profile -c Release %*
	@exit /b %ERRORLEVEL%

:publish
	@call :release
	
	@call :setenv VERSION_FILE "powershell -Command Get-Date -Format yyyyMMdd_HHmm"
	@call :setenv VERSION_NAME "powershell -Command $d = Get-Date; '{0}.{1}.{2}.{3}' -f $d.Year, $d.Month, $d.Day, ($d.Hour * 100 + $d.Minute)"
	@set VERSION=%VERSION_NAME%
	git tag %VERSION%
	git push origin %VERSION%
	gh release create %VERSION% %PROJ%-lib-%VERSION_FILE%.zip -t %VERSION% > nul
	call :trash %PROJ%-%VERSION_FILE%.zip
	call :trash %PROJ%-lib-%VERSION_FILE%.zip
	@exit /b %ERRORLEVEL%

:setenv
	@setlocal
	@set "CMD=%~2"
	@for /f "usebackq delims=" %%x in (`cmd /c "!CMD!"`) do @(
		@endlocal
		@set %1=%%x
		@exit /b %ERRORLEVEL%
	)
	@endlocal
	@exit /b %ERRORLEVEL%

:trash
	@powershell -NoProfile -Command "(New-Object -ComObject Shell.Application).NameSpace(10).MoveHere('%~f1')"
	@exit /b %ERRORLEVEL%
