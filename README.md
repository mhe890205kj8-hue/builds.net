# builds.net

Ejemplo de GitHub Actions para compilar una aplicación de consola con .NET 10,
ejecutar pruebas unitarias con MSTest y guardar la aplicación como artefacto.

## Ejecutar en local

Desde la raíz del repositorio, con el SDK de .NET 10 instalado:

```sh
dotnet restore BuildsNet.slnx
dotnet build BuildsNet.slnx --configuration Release --no-restore
dotnet test BuildsNet.slnx --configuration Release --no-build
dotnet publish src/BuildsNet/BuildsNet.csproj --configuration Release --no-build --output artifacts/app
dotnet artifacts/app/BuildsNet.dll Ada
```

La última orden imprime `¡Hola, Ada!`.

## Probar en GitHub Actions

El [workflow](.github/workflows/build.yml) se ejecuta con cada push y al abrir o
actualizar un pull request hacia `main`. Cuando el archivo esté en la rama
predeterminada, también puedes ejecutarlo desde **Actions → Build .NET → Run workflow**.

En una ejecución exitosa, abre **Artifacts** y descarga `builds-net`. Descomprime
el archivo y ejecuta `dotnet BuildsNet.dll Ada` desde esa carpeta. La aplicación
publicada requiere el runtime de .NET 10.

Para comprobar que las pruebas bloquean el artefacto, cambia temporalmente uno
de los saludos esperados en `tests/BuildsNet.Tests/SaludoTests.cs` y sube el cambio
a una rama de prueba. El paso **Ejecutar pruebas** debe fallar y el artefacto no
se generará.
