#!/bin/sh
# Confere se o código C# compila, fora do Windows (numa sessão na nuvem, por exemplo). O Iris.exe que sai daqui serve só para as provas (provar.sh); o de verdade é o do montar.ps1, no Windows.
# Precisa do .NET SDK (apt-get install dotnet-sdk-8.0). Usa as peças de referência do .NET Framework 4.8 e do Windows e a regra do C# 5. Nenhuma linha na saída = compilou.
cd "$(dirname "$0")" && dotnet build Iris.csproj -nologo -v q 2>&1 | grep -E "error" | sed -E 's#.*/([A-Za-z]+\.cs)\(#\1(#; s/ \[.*//' | sort -u
