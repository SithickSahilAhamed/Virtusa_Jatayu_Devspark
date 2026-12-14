/**
 * Calculates the Hamming distance between two hex hashes.
 */
export function getHammingDistance(hashA, hashB) {
    if (!hashA || !hashB || hashA.length !== hashB.length)
        return 64;
    let dist = 0;
    for (let i = 0; i < hashA.length; i++) {
        const valA = parseInt(hashA[i], 16);
        const valB = parseInt(hashB[i], 16);
        let xor = valA ^ valB;
        while (xor > 0) {
            dist += xor & 1;
            xor >>= 1;
        }
    }
    return dist;
}
export const hammingDistance = getHammingDistance;
// Same bit order as EvidenceImages. Browser resampling can differ, so matching is advisory.
export function checkPixels(pixels,existingHashes=[]){
    const gray=i=>Math.round((299*pixels[i*4]+587*pixels[i*4+1]+114*pixels[i*4+2])/1000);
    let bits=0n;
    for(let y=0;y<8;y++)for(let x=0;x<8;x++)
        if(gray(y*9+x)>gray(y*9+x+1))bits|=1n<<BigInt(y*8+x);
    const perceptualHash=bits.toString(16).padStart(16,'0');
    const matched=existingHashes.find(x=>/^[a-f0-9]{16}$/i.test(x.pHash)&&getHammingDistance(perceptualHash,x.pHash)<=5);
    return {verdict:matched?'POSSIBLE_DUPLICATE':'PENDING',perceptualHash,isDuplicate:!!matched,matchedId:matched?.id};
}
export async function analyzeImageAuthenticity(url,_name,existingHashes=[]){
    if(!url)return {verdict:'UNAVAILABLE'};
    if(typeof Image==='undefined'||typeof document==='undefined')return {verdict:'UNSUPPORTED'};
    try{
        const image=new Image();
        image.crossOrigin='anonymous';image.src=url;
        await image.decode();
        const canvas=document.createElement('canvas');
        canvas.width=9;canvas.height=8;
        const ctx=canvas.getContext('2d');
        if(!ctx)return {verdict:'UNSUPPORTED'};
        ctx.drawImage(image,0,0,9,8);
        return {...checkPixels(ctx.getImageData(0,0,9,8).data,existingHashes),width:image.naturalWidth,height:image.naturalHeight};
    }catch{return {verdict:'FAILED'};}
}
