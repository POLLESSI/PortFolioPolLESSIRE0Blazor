// Adaptation du calcul solaire de POLLESSI/CitizenHackathon2025V5.Blazor,
// wwwroot/js/app/earthRotation.js. UTC uniquement, sans double correction du fuseau.
const toRad = d => d * Math.PI / 180;
const toDeg = r => r * 180 / Math.PI;
const fixAngle = a => ((a % 360) + 360) % 360;
function isDay(now, latDeg = 50.85, lonDeg = 4.35) {
    const T = (now.getTime() / 86400000 + 2440587.5 - 2451545) / 36525;
    const L0 = fixAngle(280.46646 + T * (36000.76983 + T * 0.0003032));
    const M = fixAngle(357.52911 + T * (35999.05029 - 0.0001537 * T));
    const e = 0.016708634 - T * (0.000042037 + 0.0000001267 * T);

    const Mrad = toRad(M);
    const C =
        (1.914602 - T * (0.004817 + 0.000014 * T)) * Math.sin(Mrad) +
        (0.019993 - 0.000101 * T) * Math.sin(2 * Mrad) +
        0.000289 * Math.sin(3 * Mrad);
    const trueLong = L0 + C;
    const omega = 125.04 - 1934.136 * T;
    const lambda = trueLong - 0.00569 - 0.00478 * Math.sin(toRad(omega));

    const epsilon0 =
        23 +
        (26 + (21.448 - T * (46.815 + T * (0.00059 - 0.001813 * T))) / 60) / 60;
    const epsilon = epsilon0 + 0.00256 * Math.cos(toRad(omega));

    const decl = toDeg(
        Math.asin(
            Math.sin(toRad(epsilon)) * Math.sin(toRad(lambda))
        )
    );

    const y = Math.tan(toRad(epsilon / 2)) ** 2;
    const Etime = 4 * toDeg(
        y * Math.sin(2 * toRad(L0)) -
        2 * e * Math.sin(Mrad) +
        4 * e * y * Math.sin(Mrad) * Math.cos(2 * toRad(L0)) -
        0.5 * y * y * Math.sin(4 * toRad(L0)) -
        1.25 * e * e * Math.sin(2 * Mrad)
    );

    const lat = toRad(latDeg);
    const h0 = toRad(-0.833);
    const cosH =
        (Math.sin(h0) - Math.sin(lat) * Math.sin(toRad(decl))) /
        (Math.cos(lat) * Math.cos(toRad(decl)));

    if (cosH < -1 || cosH > 1) {
        return cosH < 0;
    }

    const H = toDeg(Math.acos(cosH));
    const solarNoonMinUTC = 720 - 4 * lonDeg - Etime;
    const sunriseMinUTC = solarNoonMinUTC - 4 * H;
    const sunsetMinUTC = solarNoonMinUTC + 4 * H;


    const minutes = now.getUTCHours() * 60 + now.getUTCMinutes();
    return minutes >= sunriseMinUTC && minutes < sunsetMinUTC;
}
// Orthographic projection. Latitude, longitude and diffuse light only need
// computing once. Each animation frame offsets the equirectangular texture.
function sphere(canvas) {
    const n = canvas.width, ctx = canvas.getContext("2d", {alpha:true});
    const frame = ctx.createImageData(n,n), colors=frame.data;
    const offsets = new Uint32Array(n*n), u = new Uint16Array(n*n);
    const v = new Uint32Array(n*n), light = new Float32Array(n*n), rim = new Float32Array(n*n);
    const tilt=toRad(27), c=Math.cos(tilt), s=Math.sin(tilt);
    let count=0;
    for(let i=0;i<n*n;i++){
        const x=2*((i%n)+.5)/n-1, y=1-2*(Math.floor(i/n)+.5)/n;
        if(x*x+y*y>=1) continue;
        const z=Math.sqrt(1-x*x-y*y);
        const j=count++;
        offsets[j]=4*i;
        u[j]=Math.floor((.5+Math.atan2(x,z*c-y*s)/(2*Math.PI))*2048);
        v[j]=Math.min(1023,Math.floor((.5-Math.asin(y*c+z*s)/Math.PI)*1024))*2048;
        light[j]=.29+.97*Math.max(0,.71*z-.58*x+.39*y);
        rim[j]=(1-z)**3.6;
        colors[4*i+3]=Math.min(255,z*n*4);
    }
    return (texture,angle,night)=>{
        const shift=Math.floor(angle*2048);
        for(let j=0;j<count;j++){
            const to=offsets[j], from=(v[j]+((u[j]+shift)&2047))*4;
            const l=night ? 1.12 : light[j], r=rim[j];
            colors[to]=texture[from]*l+55*r;
            colors[to+1]=texture[from+1]*l+162*r+(night?5:0);
            colors[to+2]=texture[from+2]*l+242*r+(night?22:5);
        }
        ctx.putImageData(frame,0,0);
    };
}
async function pixels(name) {
    const img = new Image();
    img.src = new URL('../images/'+name+'.jpg',import.meta.url);
    await img.decode();
    const temp=document.createElement('canvas');
    temp.width=2048; temp.height=1024;
    const ctx=temp.getContext('2d');
    ctx.drawImage(img,0,0,2048,1024);
    return ctx.getImageData(0,0,2048,1024).data;
}

class PortfolioEarth extends HTMLElement {
    connectedCallback() {
        // Blazor may attach the host before inserting its children.
        this.frame = requestAnimationFrame(()=>this.setup());
    }
    disconnectedCallback() {
        cancelAnimationFrame(this.frame);
        this.cleanup?.();
    }
    async setup(){
        const canvas=this.querySelector('canvas'), button=this.querySelector('.pause');
        const clock=this.querySelector('.clock'), mode=this.querySelector('select');
        if(!canvas) return;
        const events=new AbortController(), options={signal:events.signal};
        this.cleanup=()=>events.abort();
        let textures;
        try {
            textures=await Promise.all([pixels('earth_texture'),pixels('earth_texture_night')]);
        } catch {
            if(events.signal.aborted) return;
            clock.textContent='Globe indisponible';
            button.hidden=mode.hidden=true;
            return;
        }
        if(events.signal.aborted) return;
        const reduced=matchMedia('(prefers-reduced-motion: reduce)');
        if(innerWidth<660) canvas.width=canvas.height=420;
        const draw=sphere(canvas);
        const time=new Intl.DateTimeFormat('fr-BE',{timeZone:'Europe/Brussels',hour:'2-digit',minute:'2-digit'});
        let night, paused=reduced.matches, visible=true, angle=.025, last=0;
        function update(){
            const now=new Date();
            night=mode.value==='auto' ? !isDay(now) : mode.value==='night';
            canvas.dataset.light=night?'night':'day';
            clock.textContent='Bruxelles · '+time.format(now)+' · '+(night?'Nuit':'Jour');
            draw(textures[+night],angle,night);
        }
        const loop=t=>{
            if(t-last>=50){
                if(last) angle=(angle+Math.min(t-last,150)/105000)%1;
                last=t;
                draw(textures[+night],angle,night);
            }
            this.frame=requestAnimationFrame(loop);
        };
        const run=()=>{
            cancelAnimationFrame(this.frame);
            last=0;
            button.classList.toggle('paused',paused);
            button.setAttribute('aria-label',paused?'Démarrer la rotation':'Suspendre la rotation');
            if(visible && !document.hidden){
                update();
                if(!paused) this.frame=requestAnimationFrame(loop);
            }
        };
        const observe=new IntersectionObserver(([entry])=>{visible=entry.isIntersecting;run()});
        observe.observe(canvas);
        button.addEventListener('click',()=>{paused=!paused;run()},options);
        document.addEventListener('visibilitychange',run,options);
        mode.addEventListener('change',update,options);
        reduced.addEventListener('change',()=>{paused=reduced.matches;run()},options);
        const timer=setInterval(()=>{if(visible&&!document.hidden)update()},30000);
        this.cleanup=()=>{events.abort();clearInterval(timer);observe.disconnect()};
        run();
    }
}
customElements.define('portfolio-earth',PortfolioEarth);
