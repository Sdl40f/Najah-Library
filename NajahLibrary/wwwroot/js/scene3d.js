/**
 * scene3d.js — Three.js Hero Animation for مكتبي برو
 * Floating 3D office tools with particle system
 */
(function () {
    'use strict';

    const canvas = document.getElementById('scene3d');
    if (!canvas || typeof THREE === 'undefined') return;

    // Check reduced motion preference
    const prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (prefersReducedMotion) {
        canvas.style.display = 'none';
        return;
    }

    // Disable on small screens to save performance
    if (window.innerWidth < 768) {
        canvas.style.display = 'none';
        return;
    }

    const W = canvas.clientWidth || window.innerWidth;
    const H = canvas.clientHeight || window.innerHeight;

    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(60, W / H, 0.1, 1000);
    camera.position.set(0, 0, 12);

    const renderer = new THREE.WebGLRenderer({ canvas, alpha: true, antialias: true });
    renderer.setSize(W, H);
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    renderer.setClearColor(0x000000, 0);

    // ---- Lights ----
    const ambient = new THREE.AmbientLight(0xffffff, 0.6);
    scene.add(ambient);

    const dirLight = new THREE.DirectionalLight(0xffffff, 0.8);
    dirLight.position.set(5, 10, 7);
    scene.add(dirLight);

    const pointLight1 = new THREE.PointLight(0x1a3c5e, 2, 30);
    pointLight1.position.set(-8, 4, 4);
    scene.add(pointLight1);

    const pointLight2 = new THREE.PointLight(0xe8a020, 1.5, 20);
    pointLight2.position.set(8, -4, 4);
    scene.add(pointLight2);

    // ---- Materials ----
    const matBlue = new THREE.MeshPhongMaterial({ color: 0x1a3c5e, shininess: 80 });
    const matGold = new THREE.MeshPhongMaterial({ color: 0xe8a020, shininess: 100 });
    const matGreen = new THREE.MeshPhongMaterial({ color: 0x10b981, shininess: 60 });
    const matPurple = new THREE.MeshPhongMaterial({ color: 0x8b5cf6, shininess: 60 });
    const matWireBlue = new THREE.MeshPhongMaterial({ color: 0x2d6a9f, wireframe: true, transparent: true, opacity: 0.3 });

    // ---- 3D Objects ----
    const objects = [];

    // Pencil (cylinder)
    const pencilGeo = new THREE.CylinderGeometry(0.08, 0.08, 2.5, 8);
    const pencil = new THREE.Mesh(pencilGeo, matGold);
    pencil.position.set(-4, 2, 0);
    pencil.rotation.z = Math.PI / 6;
    scene.add(pencil);
    objects.push({ mesh: pencil, speed: 0.4, amplitude: 0.6, phase: 0 });

    const pencilTip = new THREE.Mesh(new THREE.ConeGeometry(0.08, 0.4, 8), matBlue);
    pencilTip.position.set(-4 + Math.sin(Math.PI / 6) * 1.45, 2 + Math.cos(Math.PI / 6) * 1.45, 0);
    pencilTip.rotation.z = Math.PI / 6;
    scene.add(pencilTip);
    objects.push({ mesh: pencilTip, speed: 0.4, amplitude: 0.6, phase: 0 });

    // Notebook (box)
    const notebookGeo = new THREE.BoxGeometry(1.8, 2.4, 0.15);
    const notebook = new THREE.Mesh(notebookGeo, matBlue);
    notebook.position.set(3.5, 1.5, -1);
    notebook.rotation.y = -0.3;
    scene.add(notebook);
    objects.push({ mesh: notebook, speed: 0.3, amplitude: 0.5, phase: 1.2 });

    // Notebook lines
    for (let i = 0; i < 5; i++) {
        const lineGeo = new THREE.BoxGeometry(1.4, 0.05, 0.16);
        const line = new THREE.Mesh(lineGeo, matGold);
        line.position.set(3.5, 0.8 + i * 0.3, -1);
        scene.add(line);
        objects.push({ mesh: line, speed: 0.3, amplitude: 0.5, phase: 1.2 });
    }

    // Paperclip (torus)
    const clipGeo = new THREE.TorusGeometry(0.5, 0.06, 8, 20, Math.PI * 1.6);
    const clip = new THREE.Mesh(clipGeo, matGreen);
    clip.position.set(-2, -2, 0.5);
    scene.add(clip);
    objects.push({ mesh: clip, speed: 0.5, amplitude: 0.7, phase: 2.1 });

    // Ruler (box)
    const rulerGeo = new THREE.BoxGeometry(3, 0.2, 0.08);
    const ruler = new THREE.Mesh(rulerGeo, matPurple);
    ruler.position.set(1.5, -1.8, 0);
    ruler.rotation.z = 0.2;
    scene.add(ruler);
    objects.push({ mesh: ruler, speed: 0.35, amplitude: 0.45, phase: 0.8 });

    // Sphere (decorative)
    const sphereGeo = new THREE.SphereGeometry(0.6, 16, 16);
    const sphere = new THREE.Mesh(sphereGeo, matWireBlue);
    sphere.position.set(-5, -1, -2);
    scene.add(sphere);
    objects.push({ mesh: sphere, speed: 0.25, amplitude: 0.8, phase: 3 });

    // Octahedron (crystal accent)
    const octaGeo = new THREE.OctahedronGeometry(0.5);
    const octa = new THREE.Mesh(octaGeo, new THREE.MeshPhongMaterial({ color: 0xe8a020, shininess: 200, transparent: true, opacity: 0.8 }));
    octa.position.set(5, -2, 0);
    scene.add(octa);
    objects.push({ mesh: octa, speed: 0.6, amplitude: 0.5, phase: 1.5 });

    // ---- Particle System ----
    const particleCount = 600;
    const positions = new Float32Array(particleCount * 3);
    const colors = new Float32Array(particleCount * 3);

    const colorOptions = [
        new THREE.Color(0x1a3c5e),
        new THREE.Color(0xe8a020),
        new THREE.Color(0x10b981),
        new THREE.Color(0x8b5cf6),
        new THREE.Color(0xffffff),
    ];

    for (let i = 0; i < particleCount; i++) {
        positions[i * 3] = (Math.random() - 0.5) * 30;
        positions[i * 3 + 1] = (Math.random() - 0.5) * 20;
        positions[i * 3 + 2] = (Math.random() - 0.5) * 15 - 5;
        const c = colorOptions[Math.floor(Math.random() * colorOptions.length)];
        colors[i * 3] = c.r;
        colors[i * 3 + 1] = c.g;
        colors[i * 3 + 2] = c.b;
    }

    const particleGeo = new THREE.BufferGeometry();
    particleGeo.setAttribute('position', new THREE.BufferAttribute(positions, 3));
    particleGeo.setAttribute('color', new THREE.BufferAttribute(colors, 3));

    const particleMat = new THREE.PointsMaterial({
        size: 0.08,
        vertexColors: true,
        transparent: true,
        opacity: 0.7,
        sizeAttenuation: true
    });

    const particles = new THREE.Points(particleGeo, particleMat);
    scene.add(particles);

    // ---- Mouse interaction ----
    const mouse = { x: 0, y: 0 };
    document.addEventListener('mousemove', (e) => {
        mouse.x = (e.clientX / window.innerWidth) * 2 - 1;
        mouse.y = -(e.clientY / window.innerHeight) * 2 + 1;
    });

    // ---- Animation Loop ----
    let animId;
    const clock = new THREE.Clock();

    function animate() {
        animId = requestAnimationFrame(animate);
        const t = clock.getElapsedTime();

        // Float objects
        objects.forEach(({ mesh, speed, amplitude, phase }) => {
            mesh.position.y += Math.sin(t * speed + phase) * 0.003 * amplitude;
            mesh.rotation.x += 0.003;
            mesh.rotation.y += 0.004;
        });

        // Rotate particles slowly
        particles.rotation.y = t * 0.04;
        particles.rotation.x = t * 0.02;

        // Camera gentle follow mouse
        camera.position.x += (mouse.x * 1.5 - camera.position.x) * 0.02;
        camera.position.y += (mouse.y * 0.8 - camera.position.y) * 0.02;
        camera.lookAt(scene.position);

        // Animate point lights
        pointLight1.position.x = Math.sin(t * 0.5) * 8;
        pointLight2.position.x = Math.cos(t * 0.4) * 8;

        renderer.render(scene, camera);
    }

    animate();

    // ---- Resize ----
    function onResize() {
        const w = canvas.clientWidth || window.innerWidth;
        const h = canvas.clientHeight || window.innerHeight;
        camera.aspect = w / h;
        camera.updateProjectionMatrix();
        renderer.setSize(w, h);
    }

    window.addEventListener('resize', onResize);

    // ---- Cleanup ----
    window.addEventListener('beforeunload', () => {
        cancelAnimationFrame(animId);
        renderer.dispose();
        particleGeo.dispose();
        particleMat.dispose();
    });
})();
