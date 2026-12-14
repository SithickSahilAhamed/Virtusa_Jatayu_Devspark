import {login,call,assert,log} from './qa-client.mjs';
await login();
await call('/v1/audit-events/AUD-1001',undefined,409);
assert.equal((await call('/v1/audit-events/integrity/verify',{})).status,'VALID');
const row=(await call('/v1/audit-events?size=1')).content[0];
assert.equal(row.eventCode,'AUD-'+(1000+Number(row.sequenceNumber)));
assert.equal((await call('/v1/audit-events/'+row.eventCode)).id,row.id);
assert.equal(await call('/v1/audit-events/integrity/'+row.id),true);
console.log(log.length,'checks on audit event',row.eventCode);