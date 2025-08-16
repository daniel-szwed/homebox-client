# homebox-client

/usr/local/share/dotnet/packs/Microsoft.iOS.Sdk.net9.0_18.5/18.5.9215/targets/Xamarin.Shared.Sdk.targets(1394,3): error : Failed to AOT compile aot-instances.dll, the AOT compiler exited with code 137.

Build failed with 1 error(s) and 72 warning(s) in 3864,8s

find . -type d \( -name "bin" -o -name "obj" \) -exec rm -rf {} +

dotnet restore

dotnet publish -f net9.0-ios -c Debug -p:ArchiveOnBuild=true -p:RuntimeIdentifier=ios-arm64
