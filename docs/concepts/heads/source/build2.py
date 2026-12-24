s=open('hats.js',encoding='utf-8').read()
s=s[:s.index('// ---------------------------------------------------------------- faces')]
a=s.index('const LOOK={');b=s.index("// ---------------------------------------------------------------- hands")
s=s[:a]+"const LOOK={wick:{skin:'#ffd98a',shade:'#b9781f',hot:'#fffaf0'},reed:{skin:'#a9efd0',shade:'#2a8a6c',hot:'#f5fffa'},tallow:{skin:'#fbf0d4',shade:'#a8946a',hot:'#ffffff'},glim:{skin:'#a9c1ff',shade:'#3f62cc',hot:'#f6f9ff'}};\n"+open('hand.js',encoding='utf-8').read()
js=s+open('head2.js',encoding='utf-8').read()
page=open('page2.js',encoding='utf-8').read()
html='''<!doctype html><html><head><meta charset="utf-8"><style>
body{margin:0;font-family:var(--font-sans,system-ui);color:var(--foreground)}section{margin:0 0 24px}h3{margin:0 0 4px;font-size:17px;font-weight:600}p{margin:0 0 10px;font-size:14px;line-height:1.45;color:var(--muted-foreground)}
svg{display:block;width:100%;height:auto;border-radius:var(--radius,8px)}.names{display:grid;grid-template-columns:repeat(4,1fr);font-size:12.5px;text-align:center;margin:6px 0 0;color:var(--muted-foreground)}
</style></head><body><div id="o"></div><script>'''+open('art.js',encoding='utf-8').read()+'</script><script>'+js+'</script><script>'+page+'</script></body></html>'
open('hair.html','w',encoding='utf-8').write(html);print(len(html))
