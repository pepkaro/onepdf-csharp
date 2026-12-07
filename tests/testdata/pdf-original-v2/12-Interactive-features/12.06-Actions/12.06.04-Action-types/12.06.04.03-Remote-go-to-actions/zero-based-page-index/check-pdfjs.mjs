// SPDX-License-Identifier: MIT
// Unexecuted public PDF.js semantic check; never follow unsafeUrl.
import fs from "node:fs";import path from "node:path";import crypto from "node:crypto";
import {createRequire} from "node:module";import {fileURLToPath} from "node:url";
const root=path.dirname(fileURLToPath(import.meta.url)),require=createRequire(import.meta.url);
const canvas=require("./js/node_modules/@napi-rs/canvas");
for(const n of ["DOMMatrix","Path2D","ImageData"])globalThis[n]??=canvas[n];
const pdfjs=await import("./js/node_modules/pdfjs-dist/legacy/build/pdf.mjs");
if(pdfjs.version!=="6.5.438"||pdfjs.build!=="0a4153349")throw Error("PIN");
const sha=x=>crypto.createHash("sha256").update(x).digest("hex");
const oracle=JSON.parse(fs.readFileSync(path.join(root,"oracle.json"))),freeze=JSON.parse(fs.readFileSync(path.join(root,"freeze.json"))),data=fs.readFileSync(path.join(root,"original.pdf"));
if(sha(data)!==freeze.pdfSha256)throw Error("INPUT");
const task=pdfjs.getDocument({data:new Uint8Array(data),useSystemFonts:false,disableFontFace:true,isEvalSupported:false,stopAtErrors:true});
const doc=await task.promise,page=await doc.getPage(1),annotations=await page.getAnnotations({intent:"display"}),rows=[];
if(annotations.length!==3)throw Error("ROUTES");
for(const exp of oracle.expected){
 const a=annotations[exp.linkIndex];let actual;
 if(oracle.id==="ISO-GOTOR-ZERO-BASED-PAGE-01"){
  let d;
  if(exp.remote){if(typeof a.unsafeUrl!=="string")throw Error("Public remote route unavailable");const n=a.unsafeUrl.indexOf("#");if(n<0)throw Error("No remote destination fragment");d=JSON.parse(decodeURIComponent(a.unsafeUrl.slice(n+1)));}
  else d=a.dest;
  actual={remote:Number.isInteger(d[0]),pageIndex:exp.remote?d[0]:await doc.getPageIndex(d[0]),fit:d[1].name};
  const want={remote:exp.remote,pageIndex:exp.pageIndex,fit:exp.fit};
  if(JSON.stringify(actual)!==JSON.stringify(want))throw Error(JSON.stringify({actual,want}));
  if(exp.fit==="XYZ"&&JSON.stringify(d.slice(2))!==JSON.stringify([exp.left,exp.top,exp.zoom]))throw Error("XYZ tuple");
 }else{
  if(typeof a.unsafeUrl!=="string")throw Error("Public FileName reference route unavailable");
  actual=decodeURIComponent(a.unsafeUrl.split("#",1)[0]);
  if(actual!==exp.fileName)throw Error(JSON.stringify({actual,expected:exp.fileName}));
 }
 rows.push({linkIndex:exp.linkIndex,actual});
}
await task.destroy();
const receipt={id:oracle.id,scope:"Public getAnnotations metadata only; unsafeUrl parsed as data and never followed.",pdfjs:pdfjs.version,build:pdfjs.build,node:process.version,pdfSha256:sha(data),passed:rows.length,rows};
fs.writeFileSync(path.join(root,"pdfjs-receipt.json"),JSON.stringify(receipt,null,2)+"\n");console.log(JSON.stringify(receipt,null,2));
