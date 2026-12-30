O="$1"; S="$2"; P="powershell -NoProfile -ExecutionPolicy Bypass -File"
python mentira.py pedidos.log & M=$!
trap "kill $M" EXIT
echo "### com IA de mentira"; $P vivo-ia.ps1 "$O" "$S"
echo "### IA fora do PC"; $P vivo-ia.ps1 "$O" "$S" "http://example.com" -fora
echo "### pedidos recebidos"; cat pedidos.log
echo "### regressao, sem IA"; IRIS_HISTORICO_TESTE="$S\\Historico de teste" $P vivo.ps1 "$O" "$S"
