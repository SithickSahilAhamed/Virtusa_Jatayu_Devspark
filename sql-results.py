from pathlib import Path
from collections import Counter
import re, json
root=Path(__file__).resolve().parent
def read(name):return json.loads((root/name).read_text(encoding='utf-8-sig'))
routes=read('endpoints.json')+[
 ['AuthController','PATCH','/api/auth/me'],
 ['AuthController','GET','/api/auth/me/activity'],
 ['HumanReviewController','PUT','/api/v1/human-reviews/{reviewId}/checklist'],
 ['EvidenceController','GET','/api/v1/evidence']]
suites='api portfolio dashboard evidence quality reviews finance payments concurrency analytics worker intelligence coverage'.split()
checks={name:read(name+'-results.json') for name in suites}
checks.update({k:read(k+'.json') for k in ['persistence-before','persistence-after']})
counts={}
calls=[]
for name,rows in checks.items():
 if not rows or not all(r['status']==r['expected'] and r['ok'] for r in rows):raise RuntimeError(name)
 counts[name]=len(rows)
 calls+=rows
print(counts)
print(len(calls),Counter(r['method'] for r in calls),Counter(r['status'] for r in calls))
matched=Counter()
unmatched=set()
for r in calls:
 if not 200<=r['status']<300:continue
 path='/api'+r['path'].split('?')[0]
 options=[route for route in routes if r['method']==route[1] and re.fullmatch(re.sub(r'\{[^}]+\}',r'[^/]+',route[2]),path,re.I)]
 if not options:unmatched.add((r['method'],path));continue
 matched[tuple(min(options,key=lambda r:r[2].count('{')))]+=1
print('Original endpoints',len(routes)-4,'total',len(routes),'covered',len(matched),'missing', [route for route in routes if not matched[tuple(route)]][:12])
print('Unmatched',list(unmatched)[:5])
rows=['controller,method,route,successful_requests']+[f'{c},{v},{p},{matched[c,v,p]}' for c,v,p in routes]
(root/'sql-endpoint-coverage.csv').write_text('\n'.join(rows)+'\n')
visits=read('sql-browser.json')
print('Browser',len(visits),Counter(x['role'] for x in visits),'errors',sum(len(v['failures']) for v in visits),'alerts',sum(len(v['alerts']) for v in visits),'requests',sum(len(v['api']) for v in visits),'failures',sum(s>=400 for v in visits for s,p in v['api']),'unauthorized',sum(x['landed']=='/unauthorized' for x in visits))
print('Redirects',Counter(x['landed'] for x in visits if x['landed']=='/login'))
print('Auth API',Counter(x['status'] for x in calls if x['status'] in (401,403)))
