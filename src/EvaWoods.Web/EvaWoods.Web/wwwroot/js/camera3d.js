// Camera 3D pentru tab-ul Corpuri. Scena doar desenează ce primește din C# (Scena3DDto);
// nu calculează nimic. Unitatea din scenă este metrul (mm / 1000).
import * as THREE from './three/three.module.js';
import { OrbitControls } from './three/OrbitControls.js';

const MM = 0.001;
const instante = new Map();

const CULORI = {
    corp: 0xf3efe7,
    usa: 0xd9c2a0,
    sertar: 0xcfb48c,
    vase: 0xd9c2a0,
    cuptor: 0x2b2b2b,
    blat: 0x5b5b5b,
    soclu: 0x3a3a3a,
    podea: 0xe8e4dc,
    perete: 0xf7f7f5,
    selectat: 0x2e7d32
};

export function init(element, dotNetRef) {
    const renderer = new THREE.WebGLRenderer({ antialias: true });
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    renderer.shadowMap.enabled = false;
    element.appendChild(renderer.domElement);

    const scene = new THREE.Scene();
    scene.background = new THREE.Color(0xfafafa);

    const camera = new THREE.PerspectiveCamera(45, 1, 0.01, 100);
    const controls = new OrbitControls(camera, renderer.domElement);
    controls.enableDamping = true;
    controls.maxPolarAngle = Math.PI / 2 - 0.02;

    scene.add(new THREE.HemisphereLight(0xffffff, 0xb0a898, 1.6));
    const soare = new THREE.DirectionalLight(0xffffff, 1.4);
    soare.position.set(2, 5, 4);
    scene.add(soare);

    const lume = new THREE.Group();
    scene.add(lume);

    const stare = {
        renderer, scene, camera, controls, lume, dotNetRef, element,
        corpuri: new Map(), selectat: null, date: null, cadru: 0, oprit: false
    };

    // Click (fără tragere) pe un corp îl selectează și anunță Blazor.
    const raycaster = new THREE.Raycaster();
    let apasat = null;
    renderer.domElement.addEventListener('pointerdown', e => { apasat = { x: e.clientX, y: e.clientY }; });
    renderer.domElement.addEventListener('pointerup', e => {
        if (!apasat || Math.hypot(e.clientX - apasat.x, e.clientY - apasat.y) > 5) return;
        const r = renderer.domElement.getBoundingClientRect();
        const p = new THREE.Vector2(((e.clientX - r.left) / r.width) * 2 - 1, -((e.clientY - r.top) / r.height) * 2 + 1);
        raycaster.setFromCamera(p, camera);
        const lovit = raycaster.intersectObjects([...stare.corpuri.values()], true)[0];
        let obiect = lovit?.object;
        while (obiect && !obiect.userData.corpId) obiect = obiect.parent;
        if (obiect) {
            selecteaza(element, obiect.userData.corpId);
            dotNetRef.invokeMethodAsync('CorpSelectatIn3D', obiect.userData.corpId);
        }
    });

    stare.observator = new ResizeObserver(() => redimensioneaza(stare));
    stare.observator.observe(element);
    redimensioneaza(stare);

    const bucla = () => {
        if (stare.oprit) return;
        stare.cadru = requestAnimationFrame(bucla);
        controls.update();
        renderer.render(scene, camera);
    };
    bucla();

    instante.set(element, stare);
}

export function actualizeaza(element, date) {
    const stare = instante.get(element);
    if (!stare) return;

    const primaData = stare.date === null;
    stare.date = date;
    golesteGrup(stare.lume);
    stare.corpuri.clear();

    const L = date.lungime * MM, W = date.latime * MM, H = date.inaltime * MM;
    construiesteCamera(stare.lume, L, W, H);

    for (const corp of date.corpuri) {
        const grup = construiesteCorp(corp);
        aseazaPePerete(grup, corp, L, W);
        stare.lume.add(grup);
        stare.corpuri.set(corp.id, grup);
    }

    if (stare.selectat) evidentiaza(stare, stare.selectat, true);
    if (primaData) vedere(element, 'perspectiva');
}

export function selecteaza(element, corpId) {
    const stare = instante.get(element);
    if (!stare) return;
    if (stare.selectat) evidentiaza(stare, stare.selectat, false);
    stare.selectat = corpId;
    if (corpId) evidentiaza(stare, corpId, true);
}

export function vedere(element, fel) {
    const stare = instante.get(element);
    if (!stare?.date) return;
    const L = stare.date.lungime * MM, W = stare.date.latime * MM, H = stare.date.inaltime * MM;
    const centru = new THREE.Vector3(L / 2, H * 0.35, W / 2);
    const dist = Math.max(L, W) * 1.25 + 1;

    if (fel === 'sus') {
        stare.camera.position.set(L / 2, dist * 1.6, W / 2 + 0.001);
        stare.controls.target.set(L / 2, 0, W / 2);
    } else {
        // Din colțul de jos-dreapta al camerei, privind spre pereții 1 și 4.
        stare.camera.position.set(L / 2 + dist * 0.45, H * 0.9 + dist * 0.35, W + dist * 0.7);
        stare.controls.target.copy(centru);
    }
    stare.controls.update();
}

// Aduce cardul corpului din listă în vizor, după un click în 3D.
export function aratacard(corpId) {
    document.getElementById('corp-' + corpId)?.scrollIntoView({ behavior: 'smooth', block: 'center' });
}

export function dispose(element) {
    const stare = instante.get(element);
    if (!stare) return;
    stare.oprit = true;
    cancelAnimationFrame(stare.cadru);
    stare.observator.disconnect();
    golesteGrup(stare.lume);
    stare.controls.dispose();
    stare.renderer.dispose();
    stare.renderer.domElement.remove();
    instante.delete(element);
}

// ---------- Construcție ----------

function redimensioneaza(stare) {
    const w = stare.element.clientWidth || 300;
    const h = stare.element.clientHeight || 300;
    stare.renderer.setSize(w, h, false);
    stare.renderer.domElement.style.width = '100%';
    stare.renderer.domElement.style.height = '100%';
    stare.camera.aspect = w / h;
    stare.camera.updateProjectionMatrix();
}

function material(culoare, extra = {}) {
    return new THREE.MeshStandardMaterial({ color: culoare, roughness: 0.75, metalness: 0.0, ...extra });
}

function cutie(l, h, a, culoare) {
    const mesh = new THREE.Mesh(new THREE.BoxGeometry(l, h, a), material(culoare));
    const muchii = new THREE.LineSegments(
        new THREE.EdgesGeometry(mesh.geometry),
        new THREE.LineBasicMaterial({ color: 0x8a8378, transparent: true, opacity: 0.55 }));
    mesh.add(muchii);
    return mesh;
}

function construiesteCamera(grup, L, W, H) {
    const podea = new THREE.Mesh(new THREE.PlaneGeometry(L, W), material(CULORI.podea));
    podea.rotation.x = -Math.PI / 2;
    podea.position.set(L / 2, 0, W / 2);
    grup.add(podea);

    // Pereții vizibili doar din interior (BackSide pe o cutie), ca să nu acopere camera la rotire.
    const pereti = new THREE.Mesh(
        new THREE.BoxGeometry(L, H, W),
        material(CULORI.perete, { side: THREE.BackSide, transparent: true, opacity: 0.55 }));
    pereti.position.set(L / 2, H / 2, W / 2);
    grup.add(pereti);

    const contur = new THREE.LineSegments(
        new THREE.EdgesGeometry(new THREE.BoxGeometry(L, H, W)),
        new THREE.LineBasicMaterial({ color: 0xb8b2a7 }));
    contur.position.copy(pereti.position);
    grup.add(contur);
}

// Corpul se construiește local: lățimea pe X (de la 0), înălțimea pe Y de la pardoseală,
// adâncimea pe Z cu spatele la 0 (pe perete) și fața la +adâncime.
function construiesteCorp(c) {
    const grup = new THREE.Group();
    grup.userData.corpId = c.id;
    grup.name = c.nume;

    const l = c.latime * MM, h = c.inaltime * MM, a = c.adancime * MM;
    const baza = c.bazaY * MM;

    const carcasa = cutie(l, h, a, CULORI.corp);
    carcasa.position.set(l / 2, baza + h / 2, a / 2);
    carcasa.userData.carcasa = true;
    grup.add(carcasa);

    // Soclul, retras 50 mm de la față.
    if (c.soclu > 0) {
        const retragere = 0.05;
        const s = cutie(l, c.soclu * MM, Math.max(a - retragere, 0.05), CULORI.soclu);
        s.position.set(l / 2, (c.soclu * MM) / 2, (a - retragere) / 2);
        grup.add(s);
    }

    // Blatul, cu 20 mm peste față.
    if (c.blat > 0) {
        const surplus = 0.02;
        const b = cutie(l, c.blat * MM, a + surplus, CULORI.blat);
        b.position.set(l / 2, baza + h + (c.blat * MM) / 2, (a + surplus) / 2);
        grup.add(b);
    }

    const grosimeFront = 0.018;
    for (const f of c.fronturi) {
        const fl = f.latime * MM, fh = f.inaltime * MM;
        if (fl <= 0 || fh <= 0) continue;
        const front = cutie(fl, fh, f.fel === 'cuptor' ? 0.004 : grosimeFront, CULORI[f.fel] ?? CULORI.usa);
        front.position.set(f.x * MM + fl / 2, baza + f.y * MM + fh / 2, a + grosimeFront / 2);
        grup.add(front);

        if (f.fel === 'usa' || f.fel === 'sertar') adaugaManer(grup, f, baza, a + grosimeFront, c);
    }

    return grup;
}

// Mâner simplu: orizontal sus la sertare, vertical lângă margine la uși.
function adaugaManer(grup, f, baza, fata, c) {
    const x = f.x * MM, y = baza + f.y * MM, fl = f.latime * MM, fh = f.inaltime * MM;
    const mat = material(0x9e9e9e, { metalness: 0.6, roughness: 0.35 });
    let geom, px, py;
    if (f.fel === 'sertar') {
        geom = new THREE.BoxGeometry(Math.min(0.128, fl * 0.6), 0.012, 0.025);
        px = x + fl / 2;
        py = y + fh - 0.04;
    } else {
        geom = new THREE.BoxGeometry(0.012, Math.min(0.128, fh * 0.5), 0.025);
        // La corpurile suspendate mânerul stă jos, la celelalte sus.
        const sus = c.bazaY < 1000;
        px = x + fl - 0.035;
        py = sus ? y + fh - 0.1 : y + 0.1;
    }
    const m = new THREE.Mesh(geom, mat);
    m.position.set(px, py, fata + 0.0125);
    grup.add(m);
}

// Pereți văzuți de sus: 1 sus (z = 0), 2 dreapta (x = L), 3 jos (z = W), 4 stânga (x = 0).
// Poziția pe perete crește de la stânga la dreapta, cum îl vezi stând cu fața la el.
function aseazaPePerete(grup, c, L, W) {
    const p = c.pozitie * MM;
    switch (c.perete) {
        case 1: grup.position.set(p, 0, 0); grup.rotation.y = 0; break;
        case 2: grup.position.set(L, 0, p); grup.rotation.y = -Math.PI / 2; break;
        case 3: grup.position.set(L - p, 0, W); grup.rotation.y = Math.PI; break;
        case 4: grup.position.set(0, 0, W - p); grup.rotation.y = Math.PI / 2; break;
    }
}

function evidentiaza(stare, corpId, activ) {
    const grup = stare.corpuri.get(corpId);
    if (!grup) return;
    grup.traverse(o => {
        if (o.isMesh && o.material?.emissive) {
            o.material.emissive.setHex(activ ? CULORI.selectat : 0x000000);
            o.material.emissiveIntensity = activ ? 0.35 : 0;
        }
    });
}

function golesteGrup(grup) {
    for (const copil of [...grup.children]) {
        copil.traverse(o => {
            o.geometry?.dispose();
            if (Array.isArray(o.material)) o.material.forEach(m => m.dispose());
            else o.material?.dispose();
        });
        grup.remove(copil);
    }
}
