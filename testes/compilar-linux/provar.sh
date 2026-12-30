#!/bin/bash
# Roda as provas da Íris fora do Windows. Precisa de dotnet-sdk-8.0, mono-complete e gcc. Nada abre na tela e nada do que ela sabe da pessoa é usado.
#   ./provar.sh                        roda Aprende, Outras, Programa, Pesquisa (esta usa a internet) Som (a voz por cima de música, numa sala simulada) e Garimpo (a procura com filtros, com páginas de mentira)
#   ./provar.sh frases <entrada.txt>   mostra o que ela entende de cada frase (frase, ação, alvo, número, pergunta)
# ProvaMundo pede uma pasta com era5.csv e hadm.csv; ProvaVideos pede assuntos e usa o YouTube.
# As janelas do Windows são de mentira aqui: isto prova o entendimento e as contas, não a tela, o microfone, o Spotify nem o Power BI.
set -e; A="$(cd "$(dirname "$0")" && pwd)"; I="$(cd "$A/../../Iris" && pwd)"; D="$A/obj/provas"; mkdir -p "$D/casa"
e="$("$A/conferir.sh")"; [ -z "$e" ] || { echo "$e"; exit 1; }; [ -f "$A/tiraref/bin/tiraref.dll" ] || dotnet build "$A/tiraref" -nologo -v q -o "$A/tiraref/bin" >/dev/null
P=~/.nuget/packages; R="$(ls -d $P/microsoft.netframework.referenceassemblies.net48/*/build/.NETFramework/v4.8 | tail -1)"; L="PresentationFramework.dll PresentationCore.dll WindowsBase.dll System.Xaml.dll UIAutomationTypes.dll UIAutomationClient.dll UIAutomationProvider.dll System.Speech.dll"
cd "$D"; cp -f "$A/bin/Debug/net48/Iris.exe" "$I/habilidades.json" "$I/iris-config.json" .; for w in $L; do cp -f "$R/$w" .; done
for b in Windows.Foundation.UniversalApiContract Windows.Foundation.FoundationContract; do cp -f "$(ls $P/microsoft.windows.sdk.contracts/*/ref/netstandard2.0/$b.winmd | tail -1)" $b.dll; done
NATIVAS=Iris.exe dotnet "$A/tiraref/bin/tiraref.dll" $L Windows.Foundation.UniversalApiContract.dll Windows.Foundation.FoundationContract.dll >/dev/null; gcc -w -shared -fPIC -fno-builtin -o libnativas.so nativas.c
export IRIS_VOZES="$A/../voz" HOME="$D/casa" IRIS_CRIAR_NAO_ABRE=1 IRIS_PYTHON="${IRIS_PYTHON:-$(command -v python3)}" LC_ALL=C.UTF-8
if [ "$1" = frases ]; then mcs -nowarn:0618 -out:Prova.exe -r:Iris.exe "$A/provas/Prova.cs" >/dev/null; mono Prova.exe "$OLDPWD/$2" saida.tsv; cat saida.tsv; exit; fi
for n in Aprende Outras Programa Pesquisa Som Garimpo; do mcs -nowarn:0618 -out:P_$n.exe -r:Iris.exe -r:System.Web.Extensions "$A/provas/Prova$n.cs" >/dev/null 2>&1; rm -rf "$D/t_$n"; mkdir -p "$D/t_$n"; (timeout 110 mono P_$n.exe "$D/t_$n" > "$n.txt" 2>&1 || true) & done; wait
for n in Aprende Outras Programa Pesquisa Som Garimpo; do echo "== $n"; grep -E "^FALHOU|Exception" "$n.txt" || true; tail -2 "$n.txt" | cut -c1-300; done
