using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController,Route("api/v1/notices")]
public sealed class NoticeSearchController(InfraDb db):ControllerBase
{
    [HttpGet,AllowAnonymous,ResponseCache(NoStore=true)]
    public async Task<Envelope> Search(string? pin,string? issuer,string? category,string? status,DateTimeOffset? deadline,
        decimal? west,decimal? south,decimal? east,decimal? north,string? historyId,int page=0,int size=20){
        if(page<0||page>100000||size<1||size>100)throw new ApiFailure("Invalid page.",422);
        var query=db.Notices.AsNoTracking();
        if(historyId==null)query=query.Where(n=>!db.Notices.Any(v=>v.Root==n.Root&&v.Revision>n.Revision));
        else query=query.Where(n=>db.Notices.Any(v=>v.Id==historyId&&v.Root==n.Root));
        if(pin!=null){
            pin=pin.Trim();
            if(!System.Text.RegularExpressions.Regex.IsMatch(pin,"^[1-9][0-9]{5}$"))throw new ApiFailure("Enter a valid PIN.",422,new{pin="Six digits required"});
            query=query.Where(n=>db.TenderPins.Any(t=>t.TenderId==n.Id&&t.Pin==pin));
        }
        if(issuer!=null)query=query.Where(n=>n.Issuer==issuer);
        if(category!=null)query=query.Where(n=>n.Category==category);
        if(status!=null)query=query.Where(n=>n.Status==status);
        if(deadline!=null)query=query.Where(n=>n.Close<=deadline);
        if(west!=null||south!=null||east!=null||north!=null){
            if(!(west>=-180&&west<east&&east<=180&&south>=-90&&south<north&&north<=90))throw new ApiFailure("Provide an ordered bounding box.",422);
            query=query.Where(n=>n.Longitude>=west&&n.Longitude<=east&&n.Latitude>=south&&n.Latitude<=north);
        }
        var now=DateTimeOffset.UtcNow;
        var items=await query.OrderBy(n=>n.Close).ThenBy(n=>n.Id).Skip(page*size).Take(size).Select(n=>new{
            n.Id,n.Issuer,n.Reference,n.Revision,n.Title,n.Category,n.Eligibility,n.Source,n.Open,n.Close,n.Verified,n.Due,n.Status,
            n.RetenderId,n.PreviousId,stale=n.Outage||now>=n.Due,n.Outage,n.Longitude,n.Latitude,
            pins=db.TenderPins.Where(t=>t.TenderId==n.Id).OrderBy(t=>t.Pin).Select(t=>t.Pin).ToArray()}).ToListAsync();
        return Envelope.Ok(new{items,page,size,total=await query.CountAsync()});
    }
}
