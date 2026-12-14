import {describe,it,expect} from 'vitest';
import {validateRegister} from '../pages/registerValidation';
describe('Sprint 03 input checks',()=>{
    for(const [rule,value] of Object.entries({
        currency:{currency:'USD'},pin:{pins:['400001','000001']},dates:{start:'2027-02-01',end:'2027-01-31'},
        area:{west:22,east:20},window:{open:'2027-02-01',close:'2027-02-01'},
        unsafeSource:{open:'2027-01-01',close:'2027-02-01',source:'http://example.invalid'},
        empty:{stages:[]},polygon:{geometry:{type:'Polygon',coordinates:[]}},
        clockwise:{geometry:{type:'Polygon',coordinates:[[[1,1],[1,2],[2,1],[1,1]]]}}
    }))it('rejects '+rule,()=>expect(()=>validateRegister(value)).toThrow());
    it('balances decimal milestones',()=>{
        const stage={measure:'1 m',due:'2027-02-01'};
        const body={start:'2027-01-01',end:'2027-03-01',amount:0.3,stages:[{...stage,amount:0.1,activity:'A'},{...stage,amount:0.2,activity:'B'}]};
        expect(()=>validateRegister(body)).not.toThrow();
        expect(()=>validateRegister({...body,amount:0.4})).toThrow();
    });
});
