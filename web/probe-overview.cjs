const {chromium}=require('playwright-core');
(async()=>{
const exe=require('fs').readdirSync('/home/thrace/.cache/ms-playwright').filter(n=>/^chromium-/.test(n)).sort().reverse().flatMap(n=>['chrome-linux64/chrome','chrome-linux/chrome'].map(p=>require('path').join('/home/thrace/.cache/ms-playwright',n,p))).find(p=>require('fs').existsSync(p));
const b=await chromium.launch({executablePath:exe,args:['--no-sandbox','--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--no-proxy-server']});
const pg=await b.newPage();
pg.on('console',m=>{if(m.type()==='error')console.log('CONSOLE-ERR:',m.text().slice(0,150));});
pg.on('pageerror',e=>console.log('PAGE-ERR:',String(e).slice(0,150)));
await pg.goto('http://127.0.0.1:8791/apps/gm-kernel-progress/',{waitUntil:'networkidle'});
await pg.getByTestId('open-run-history').click();
await pg.waitForTimeout(1500);
const sel=await pg.locator('[data-testid="run-select"]').count();
const body=await pg.locator('body').textContent();
const opts=await pg.locator('[data-testid="run-select"] option').allTextContents();console.log('options:',JSON.stringify(opts.slice(0,8)));
await b.close();
})();
