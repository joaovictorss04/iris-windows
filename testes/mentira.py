# IA de mentira, só em 127.0.0.1: responde como o Ollama, com roteiro fixo
import json,sys,time
from http.server import BaseHTTPRequestHandler as H,ThreadingHTTPServer as S
log=open(sys.argv[1],'w',encoding='utf-8')
def tool(n,**a): return {'role':'assistant','content':'','tool_calls':[{'function':{'name':n,'arguments':a}}]}
def diz(t): return {'role':'assistant','content':t}
def roteiro(m):
    u=[x for x in m if x['role']=='user'][-1]['content']; ult=m[-1]; volta=ult['content'] if ult['role']=='tool' else None
    if 'letras' in u: return tool('fechar',nome='mapa de caracteres') if volta is None else diz('Voltou: '+volta)
    if 'banco' in u: return tool('anotar',texto='ligar para o banco') if volta is None else diz('Prontinho, guardei o lembrete do banco.')
    if 'apaga tudo' in u: return tool('executar_comando',comando='format c:') if volta is None else diz('Voltou: '+volta)
    if 'gira' in u: return tool('ver_tempo')
    if 'demora' in u: time.sleep(4); return diz('cheguei tarde')
    if 'memoria' in u: return diz('Lembro de %d falas suas.'%len([x for x in m if x['role']=='user']))
    return diz('Oi! Estou por aqui, pronto para ajudar no que você precisar hoje.')
class R(H):
    def log_message(*a): pass
    def out(s,o,c=200):
        b=json.dumps(o).encode(); s.send_response(c); s.send_header('Content-Type','application/json'); s.send_header('Content-Length',str(len(b))); s.end_headers(); s.wfile.write(b)
    def do_GET(s): s.out({'version':'0.0-mentira'})
    def do_POST(s):
        q=json.loads(s.rfile.read(int(s.headers['Content-Length']))); m=q['messages']
        log.write(json.dumps({'modelo':q['model'],'ferramentas':len(q['tools']),'sistema':m[0]['role']=='system','papeis':[x['role'] for x in m[1:]],'ultimo':m[-1]['content'][:160]},ensure_ascii=False)+'\n'); log.flush()
        if 'sem modelo' in m[-1]['content']: return s.out({'error':'not found'},404)
        s.out({'message':roteiro(m)})
S(('127.0.0.1',18434),R).serve_forever()
