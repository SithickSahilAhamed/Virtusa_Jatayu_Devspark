import {login,proof,request} from './qa.mjs';
import assert from 'node:assert/strict';
const delay=ms=>new Promise(resolve=>setTimeout(resolve,ms));
const officer=await login('officer');
if(process.argv.includes('--access')){
    await delay(5100);
    await request(officer,'/auth/me',null,401);
    const fresh=await request(null,'/auth/refresh',{},200,{cookie:officer.cookie});
    await request({token:fresh.data.accessToken},'/auth/me');
    console.log('PASS actual access token expiry and rotation');
}else{
    const path='/v1/delegations/revoke',body={grantId:'missing-test-grant',reason:'Expiry check'};
    const headers=await proof(officer,'officer-MANAGE-shared',path,body);
    await delay(121000);
    const denied=await request(officer,path,body,403,headers);
    assert(denied.message.includes('Fresh verification required'));
    console.log('PASS actual two-minute proof expiry');
}
