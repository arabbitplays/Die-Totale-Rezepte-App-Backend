{
  description = "dTRA backend (.NET 10 + PostgreSQL)";

  inputs.nixpkgs.url = "github:NixOS/nixpkgs/nixos-25.11";

  outputs =
    { self, nixpkgs }:
    let
      systems = [
        "x86_64-linux"
        "aarch64-linux"
        "x86_64-darwin"
        "aarch64-darwin"
      ];

      forAllSystems = f: nixpkgs.lib.genAttrs systems (system: f nixpkgs.legacyPackages.${system});
    in
    {
      packages = forAllSystems (
        pkgs:
        let
          backend = pkgs.buildDotnetModule {
            pname = "dtra-backend";
            version = "0.1.0";

            src = ./.;
            projectFile = "src/DtraBackend/DtraBackend.csproj";
            nugetDeps = ./nix/nuget-deps.json;

            dotnet-sdk = pkgs.dotnetCorePackages.sdk_10_0;
            dotnet-runtime = pkgs.dotnetCorePackages.aspnetcore_10_0;
            selfContainedBuild = false;

            executables = [ "DtraBackend" ];

            meta = {
              description = "Backend for Die Totale Rezepte App";
              mainProgram = "DtraBackend";
            };
          };
        in
        {
          default = backend;
          dtra-backend = backend;
        }
      );

      devShells = forAllSystems (
        pkgs:
        let
          dotnet = pkgs.dotnetCorePackages.sdk_10_0;
        in
        {
          default = pkgs.mkShell {
            packages = [
              dotnet
              pkgs.git
              pkgs.curl
              pkgs.jq
              # PostgreSQL client tools (`psql`, `createdb`, ...). No server is started:
              # point ConnectionStrings__DefaultConnection at an external PostgreSQL instance.
              pkgs.postgresql_17
            ];

            DOTNET_CLI_TELEMETRY_OPTOUT = "1";
            DOTNET_NOLOGO = "1";
            DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1";

            shellHook = ''
              echo "dTRA backend dev shell"
              echo "  dotnet $(dotnet --version)"
              echo "  dotnet tool restore   # installs dotnet-ef from dotnet-tools.json"
              echo "  dotnet build"
              echo "  dotnet run --project src/DtraBackend"
              echo ""
              echo "PostgreSQL is external. Example:"
              echo "  export ConnectionStrings__DefaultConnection='Host=127.0.0.1;Port=5432;Database=dtra;Username=dtra;Password=dtra'"
              echo "  export DTRA_USER_USERNAME=user"
              echo "  export DTRA_USER_PASSWORD=secret"
            '';
          };
        }
      );

      formatter = forAllSystems (pkgs: pkgs.nixfmt-rfc-style);
    };
}
