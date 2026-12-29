# Frends.Cryptography.GenerateHash
Calculate hash from input using selected algorithm. Task support following algorithms: SHA 256, SHA 384, SHA 512, HMAC SHA 256, HMAC SHA 512 and the legacy algorithms MD5 and SHA1.

**Legacy algorithms:** MD5 and SHA1 are considered weak and are flagged by security scanners. They remain selectable for compatibility only and should not be used for security purposes.

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](https://opensource.org/licenses/MIT) 
[![Build](https://github.com/FrendsPlatform/Frends.Cryptography/actions/workflows/GenerateHash.yml/badge.svg)](https://github.com/FrendsPlatform/Frends.Cryptography/actions)
![MyGet](https://img.shields.io/myget/frends-tasks/v/Frends.Cryptography.GenerateHash)
![Coverage](https://app-github-custom-badges.azurewebsites.net/Badge?key=FrendsPlatform/Frends.Cryptography/Frends.Cryptography.GenerateHash|main)

# Installing

You can install the Task via frends UI Task View or you can find the NuGet package from the following NuGet feed https://www.myget.org/F/frends-tasks/api/v2.

## Building

Rebuild the project

`dotnet build`

Run tests

`dotnet test`

Create a NuGet package

`dotnet pack --configuration Release`
