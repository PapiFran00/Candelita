/**
 * CALENDARIO CANDE & FRAN - Interactive Logic
 * Mobile touch gestures, live counter, modal opening, confetti & voucher download
 */

document.addEventListener('DOMContentLoaded', () => {
    initLiveCounter();
    initModalHandlers();
    initManualInstrucciones();
    initSpotifyPlaylistPlayer();
});

// Manejo del Manual de Instrucciones (Anti-Ansiedad)
function initManualInstrucciones() {
    const manualBackdrop = document.getElementById('candeManualBackdrop');
    const btnAceptar = document.getElementById('btnAceptarManual');
    const btnNoMostrarMas = document.getElementById('btnNoMostrarMasManual');
    const btnCerrar = document.getElementById('candeManualClose');
    const btnAbrirManual = document.getElementById('btnAbrirManual');

    if (!manualBackdrop) return;

    function cerrarManual() {
        manualBackdrop.classList.remove('active');
        document.body.style.overflow = '';
    }

    function abrirManual() {
        manualBackdrop.classList.add('active');
        document.body.style.overflow = 'hidden';
    }

    // Verificar preferencia guardada en localStorage
    const noMostrarMas = localStorage.getItem('cande_manual_no_mostrar');

    // Si NO eligió "no volver a mostrar más", se abre automáticamente al entrar
    if (noMostrarMas !== 'true') {
        setTimeout(() => {
            abrirManual();
        }, 400);
    }

    // Botón Aceptar (Cierra por esta sesión, pero la próxima que entre se vuelve a mostrar)
    if (btnAceptar) {
        btnAceptar.addEventListener('click', () => {
            cerrarManual();
            if (window.iniciarMusicaAlAzar) window.iniciarMusicaAlAzar();
            showToast('¡Disfrutá tu calendario amor! ❤️');
        });
    }

    // Botón "No volver a mostrar más" (Persiste en localStorage)
    if (btnNoMostrarMas) {
        btnNoMostrarMas.addEventListener('click', () => {
            localStorage.setItem('cande_manual_no_mostrar', 'true');
            cerrarManual();
            if (window.iniciarMusicaAlAzar) window.iniciarMusicaAlAzar();
            showToast('Reglas guardadas. ¡Que empiece la magia!');
        });
    }

    if (btnCerrar) {
        btnCerrar.addEventListener('click', cerrarManual);
    }

    if (btnAbrirManual) {
        btnAbrirManual.addEventListener('click', abrirManual);
    }

    manualBackdrop.addEventListener('click', (e) => {
        if (e.target === manualBackdrop) cerrarManual();
    });
}

// Parseo neutro sin dependencia de la zona horaria del dispositivo
function parseArgIsoAsMs(isoStr) {
    if (!isoStr) return NaN;
    const m = isoStr.match(/^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})/);
    if (!m) return Date.parse(isoStr);
    return Date.UTC(+m[1], +m[2] - 1, +m[3], +m[4], +m[5], +m[6]);
}

// 1. Contador de Relación en Vivo (Días, Horas, Minutos, Segundos — anclado al servidor)
function initLiveCounter() {
    const counterEl = document.getElementById('liveRelacionCounter');
    if (!counterEl) return;

    const startMs = parseArgIsoAsMs(counterEl.getAttribute('data-start') || '2025-12-06T00:00:00');
    const serverNowMs = parseArgIsoAsMs(counterEl.getAttribute('data-server-now'));
    const perfAnchor = performance.now();

    function update() {
        const currentMs = !isNaN(serverNowMs)
            ? serverNowMs + (performance.now() - perfAnchor)
            : Date.now();
        const diff = Math.max(0, currentMs - startMs);

        const days = Math.floor(diff / (1000 * 60 * 60 * 24));
        const hours = Math.floor((diff / (1000 * 60 * 60)) % 24);
        const minutes = Math.floor((diff / 1000 / 60) % 60);
        const seconds = Math.floor((diff / 1000) % 60);

        const elDays = document.getElementById('counterDays');
        const elHours = document.getElementById('counterHours');
        const elMinutes = document.getElementById('counterMinutes');
        const elSeconds = document.getElementById('counterSeconds');

        if (elDays) elDays.innerText = days;
        if (elHours) elHours.innerText = String(hours).padStart(2, '0');
        if (elMinutes) elMinutes.innerText = String(minutes).padStart(2, '0');
        if (elSeconds) elSeconds.innerText = String(seconds).padStart(2, '0');
    }

    update();
    setInterval(update, 1000);
}

// 2. Manejo de apertura de tarjetas y Modal
function initModalHandlers() {
    const modalBackdrop = document.getElementById('candeModalBackdrop');
    const modalContent = document.getElementById('candeModalBody');
    const closeBtn = document.getElementById('candeModalClose');

    if (!modalBackdrop || !modalContent) return;

    // Cerrar modal
    function closeModal() {
        modalBackdrop.classList.remove('active');
        document.body.style.overflow = '';
        // Pausar cualquier video que haya quedado reproduciéndose
        const videos = modalContent.querySelectorAll('video');
        videos.forEach(v => v.pause());
    }

    if (closeBtn) closeBtn.addEventListener('click', closeModal);

    modalBackdrop.addEventListener('click', (e) => {
        if (e.target === modalBackdrop) closeModal();
    });

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && modalBackdrop.classList.contains('active')) {
            closeModal();
        }
    });

    // Clicks en las tarjetas de días
    const cards = document.querySelectorAll('.day-card');
    cards.forEach(card => {
        card.addEventListener('click', () => {
            const dia = card.getAttribute('data-day');
            const estado = card.getAttribute('data-status');

            if (estado === 'BloqueadoFuturo') {
                shakeCard(card);
                showToast(`¡Epa, no seas tramposa amor! 🙈 Todavía falta para este día, ¡la magia es esperar cada sorpresa en su fecha! ✨`);
                return;
            }

            if (estado === 'Perdido') {
                showToast(`Este momento ya pasó y no se abrió en su día 🥺`);
                return;
            }

            // Cargar contenido por AJAX
            abrirDia(dia, card);
        });
    });
}

// Cargar y mostrar el detalle de un día
async function abrirDia(dia, cardElement) {
    const modalBackdrop = document.getElementById('candeModalBackdrop');
    const modalContent = document.getElementById('candeModalBody');

    // Efecto de desbloqueo en la tarjeta ("le sale el cosito")
    if (cardElement) {
        cardElement.classList.add('unlocking');
        const lockBadge = cardElement.querySelector('.lock-badge-icon');
        if (lockBadge) lockBadge.className = 'bi bi-unlock-fill lock-badge-icon text-warning';
        
        const lockCenter = cardElement.querySelector('.lock-center-icon');
        if (lockCenter) lockCenter.className = 'bi bi-unlock-fill lock-center-icon text-warning';

        if (typeof confetti === 'function') {
            confetti({ particleCount: 25, spread: 45, origin: { y: 0.6 } });
        }
    }

    try {
        modalContent.innerHTML = `
            <div class="text-center py-5">
                <div class="spinner-border text-warning" role="status"></div>
                <p class="mt-3 text-muted">Abriendo recuerdo...</p>
            </div>
        `;
        
        // Breve pausa para disfrutar la animación del candado abriéndose
        await new Promise(r => setTimeout(r, 380));

        modalBackdrop.classList.add('active');
        document.body.style.overflow = 'hidden';

        const response = await fetch(`/Calendario/Detalle?dia=${dia}`, {
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (!response.ok) {
            const errData = await response.json().catch(() => ({}));
            showToast(errData.error || 'No se pudo abrir este día.');
            modalBackdrop.classList.remove('active');
            document.body.style.overflow = '';
            if (cardElement) cardElement.classList.remove('unlocking');
            return;
        }

        const html = await response.text();
        modalContent.innerHTML = html;

        // Actualizar visualmente la tarjeta a "Abierto" y revelar su frase
        if (cardElement) {
            cardElement.classList.remove('status-disponible', 'unlocking');
            cardElement.classList.add('status-abierto');
            cardElement.setAttribute('data-opened', 'true');

            // Ocultar candado central
            const lockedCenter = cardElement.querySelector('.day-locked-center');
            if (lockedCenter) lockedCenter.style.display = 'none';

            // Mostrar frase revelada
            const revealedTitle = cardElement.querySelector('.day-title-revealed');
            const frase = cardElement.getAttribute('data-intriga') || '';
            if (revealedTitle && frase) {
                revealedTitle.innerText = frase;
                revealedTitle.style.display = 'block';
            }

            const statusPill = cardElement.querySelector('.day-status-pill');
            if (statusPill) {
                statusPill.innerHTML = '<i class="bi bi-heart-fill text-danger"></i> Descubierto';
            }
        }

        // Celebración con confetti si es día clave (6, 24, 25, 31)
        const diaNum = parseInt(dia, 10);
        if ([6, 24, 25, 31].includes(diaNum) && typeof confetti === 'function') {
            lanzarConfettiEspecial();
        }

        // Conectar botones del modal (canje y descarga)
        conectarAccionesModal(diaNum);

    } catch (err) {
        console.error(err);
        showToast('Error de conexión al abrir el día.');
        modalBackdrop.classList.remove('active');
        document.body.style.overflow = '';
        if (cardElement) cardElement.classList.remove('unlocking');
    }
}

// Conectar acciones dentro del contenido del modal
function conectarAccionesModal(diaNum) {
    // 1. Canjear vale
    const btnCanjear = document.getElementById('btnCanjearVale');
    if (btnCanjear) {
        btnCanjear.addEventListener('click', async () => {
            if (btnCanjear.disabled || btnCanjear.classList.contains('redeemed')) return;

            btnCanjear.disabled = true;
            btnCanjear.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span> Canjeando...';

            try {
                const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
                const res = await fetch('/Calendario/CanjearVale', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': token
                    },
                    body: JSON.stringify({ dia: diaNum })
                });

                const data = await res.json().catch(() => ({}));
                if (res.ok && data.success) {
                    btnCanjear.classList.add('redeemed');
                    btnCanjear.innerHTML = '<i class="bi bi-check2-circle me-1"></i> ¡Vale Canjeado! (Fran ya avisado)';
                    showToast(data.message);
                    const linkDescarga = document.getElementById('btnDescargarTicket');
                    if (linkDescarga) {
                        linkDescarga.href = `/Calendario/DescargarVale?dia=${diaNum}&t=${Date.now()}`;
                    }
                    if (typeof confetti === 'function') {
                        confetti({ particleCount: 80, spread: 60, origin: { y: 0.6 } });
                    }
                } else {
                    btnCanjear.disabled = false;
                    btnCanjear.innerHTML = '<i class="bi bi-gift-fill me-1"></i> Intentar de nuevo';
                    showToast(data.message || 'No se pudo canjear en este momento.');
                }
            } catch (e) {
                btnCanjear.disabled = false;
                btnCanjear.innerHTML = '<i class="bi bi-gift-fill me-1"></i> Intentar de nuevo';
                showToast('Error de conexión al canjear.');
            }
        });
    }

    // 2. Feedback visual al tocar Descargar comprobante (descarga directa HTTP sin bloqueos móviles)
    const btnDescargar = document.getElementById('btnDescargarTicket');
    if (btnDescargar) {
        btnDescargar.addEventListener('click', () => {
            showToast('Descargando tu vale... 🎟️✨');
        });
    }

    // 3. Compartir directo por WhatsApp (imagen PNG nativa en celular o mensaje listo)
    const btnCompartir = document.getElementById('btnCompartirVale');
    if (btnCompartir) {
        btnCompartir.addEventListener('click', async () => {
            const titulo = btnCompartir.getAttribute('data-titulo') || 'Vale Especial';
            const codigo = btnCompartir.getAttribute('data-codigo') || '';
            const textoWa = `¡Amor! Acabo de abrir mi vale del Día ${String(diaNum).padStart(2, '0')}: "${titulo}" (Código: ${codigo}) 🎟️❤️`;

            const originalHtml = btnCompartir.innerHTML;
            btnCompartir.disabled = true;
            btnCompartir.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span> Preparando...';

            try {
                const res = await fetch(`/Calendario/DescargarVale?dia=${diaNum}&inline=1&t=${Date.now()}`);
                if (res.ok && navigator.canShare && navigator.share) {
                    const blob = await res.blob();
                    const file = new File([blob], `Vale-Candela-Dia${String(diaNum).padStart(2, '0')}.png`, { type: 'image/png' });
                    if (navigator.canShare({ files: [file] })) {
                        await navigator.share({
                            title: titulo,
                            text: textoWa,
                            files: [file]
                        });
                        showToast('¡Vale listo para enviar por WhatsApp! 📱❤️');
                        return;
                    }
                }
                // Fallback directo a WhatsApp con el mensaje del vale
                window.open(`https://wa.me/?text=${encodeURIComponent(textoWa)}`, '_blank', 'noopener,noreferrer');
            } catch (err) {
                if (err?.name !== 'AbortError') {
                    window.open(`https://wa.me/?text=${encodeURIComponent(textoWa)}`, '_blank', 'noopener,noreferrer');
                }
            } finally {
                btnCompartir.disabled = false;
                btnCompartir.innerHTML = originalHtml;
            }
        });
    }

    // 4. Contador especial para el Día 22
    if (diaNum === 22) {
        initModalDay22Counter();
    }
}

// Contador en vivo dentro del Modal para el Día 22 (anclado al servidor)
function initModalDay22Counter() {
    const counterEl = document.getElementById('modalDay22Counter');
    if (!counterEl) return;
    const startMs = parseArgIsoAsMs(counterEl.getAttribute('data-start') || '2024-09-08T00:00:00');
    const serverNowMs = parseArgIsoAsMs(counterEl.getAttribute('data-server-now'));
    const perfAnchor = performance.now();

    function update() {
        const currentMs = !isNaN(serverNowMs)
            ? serverNowMs + (performance.now() - perfAnchor)
            : Date.now();
        const diff = Math.max(0, currentMs - startMs);

        const days = Math.floor(diff / (1000 * 60 * 60 * 24));
        const hours = Math.floor((diff / (1000 * 60 * 60)) % 24);
        const minutes = Math.floor((diff / 1000 / 60) % 60);
        const seconds = Math.floor((diff / 1000) % 60);

        const d = document.getElementById('day22Days');
        const h = document.getElementById('day22Hours');
        const m = document.getElementById('day22Minutes');
        const s = document.getElementById('day22Seconds');

        if (d) d.innerText = days;
        if (h) h.innerText = String(hours).padStart(2, '0');
        if (m) m.innerText = String(minutes).padStart(2, '0');
        if (s) s.innerText = String(seconds).padStart(2, '0');
    }

    update();
    const timer = setInterval(update, 1000);
    const closeBtn = document.getElementById('candeModalClose');
    if (closeBtn) closeBtn.addEventListener('click', () => clearInterval(timer), { once: true });
}

// Confetti festivo
function lanzarConfettiEspecial() {
    confetti({
        particleCount: 100,
        spread: 70,
        origin: { y: 0.5 },
        colors: ['#721c2f', '#d4af37', '#ffffff', '#2a9d8f']
    });
}

// Efecto shake si intentan abrir un día bloqueado
function shakeCard(card) {
    card.style.animation = 'shake 0.4s ease';
    setTimeout(() => {
        card.style.animation = '';
    }, 450);
}

// Toast flotante
let toastTimeout;
function showToast(msg) {
    let toast = document.getElementById('candeToast');
    if (!toast) {
        toast = document.createElement('div');
        toast.id = 'candeToast';
        toast.className = 'cande-toast';
        document.body.appendChild(toast);
    }
    toast.innerHTML = `<i class="bi bi-stars text-warning"></i> <span>${msg}</span>`;
    toast.classList.add('show');

    clearTimeout(toastTimeout);
    toastTimeout = setTimeout(() => {
        toast.classList.remove('show');
    }, 3500);
}

// ==========================================================================
// REPRODUCTOR DE PLAYLISTS DE CANDELA AL AZAR (🎸 y 💪🏻)
// ==========================================================================
let candePlaylistTracks = [];
let candeCurrentTrack = null;
let candeActiveFilter = 'all';

async function initSpotifyPlaylistPlayer() {
    const floatingBar = document.getElementById('spotifyFloatingBar');
    const barToggle = document.getElementById('spotifyBarToggle');
    const btnExpand = document.getElementById('btnSpotifyExpand');
    const titleEl = document.getElementById('spotifyActiveTitle');
    const subEl = document.getElementById('spotifyActiveSub');
    const discIcon = document.getElementById('spotifyDiscIcon');
    const btnPlayPause = document.getElementById('btnTogglePlay');
    const playPauseIcon = document.getElementById('playPauseIcon');
    const btnNext = document.getElementById('btnNextTrack');
    const btnSpotifyLink = document.getElementById('btnOpenTrackSpotify');
    const tabBtns = document.querySelectorAll('.spotify-tab-btn');
    const audio = document.getElementById('bgContinuousAudio');

    if (!floatingBar || !audio) return;

    try {
        const res = await fetch('/media/audio/playlist_tracks.json');
        if (res.ok) {
            candePlaylistTracks = await res.json();
        }
    } catch (err) {
        console.error('Error cargando temas de Spotify:', err);
    }

    function toggleDrawer(e) {
        if (e) e.stopPropagation();
        floatingBar.classList.toggle('is-expanded');
    }

    if (barToggle) barToggle.addEventListener('click', toggleDrawer);
    if (btnExpand) btnExpand.addEventListener('click', toggleDrawer);

    function actualizarUIEstado(isPlaying) {
        if (playPauseIcon) {
            playPauseIcon.className = isPlaying ? 'bi bi-pause-fill' : 'bi bi-play-fill';
        }
        if (discIcon) {
            if (isPlaying) {
                discIcon.classList.add('is-spinning');
            } else {
                discIcon.classList.remove('is-spinning');
            }
        }
    }

    function reproducirTemaAlAzar(autoPlay = true) {
        if (!candePlaylistTracks || candePlaylistTracks.length === 0) return;

        let pool = candePlaylistTracks;
        if (candeActiveFilter !== 'all') {
            pool = candePlaylistTracks.filter(t => t.playlist === candeActiveFilter);
            if (pool.length === 0) pool = candePlaylistTracks;
        }

        let eligible = pool;
        if (pool.length > 1 && candeCurrentTrack) {
            eligible = pool.filter(t => t.id !== candeCurrentTrack.id);
        }

        const randomIndex = Math.floor(Math.random() * eligible.length);
        const nextTrack = eligible[randomIndex];
        candeCurrentTrack = nextTrack;

        audio.src = nextTrack.previewUrl;
        audio.volume = 0.50;

        if (titleEl) titleEl.innerText = nextTrack.title;
        if (subEl) subEl.innerText = `${nextTrack.playlist} • Al azar`;
        if (btnSpotifyLink) btnSpotifyLink.href = nextTrack.spotifyUrl;

        if (autoPlay) {
            audio.play().then(() => {
                actualizarUIEstado(true);
            }).catch(e => {
                console.log('Esperando interacción para audio:', e);
                actualizarUIEstado(false);
            });
        }
    }

    // Al terminar una canción, pasa automáticamente a otra al azar
    audio.addEventListener('ended', () => {
        reproducirTemaAlAzar(true);
    });

    // Control Play / Pausa
    if (btnPlayPause) {
        btnPlayPause.addEventListener('click', (e) => {
            e.stopPropagation();
            if (audio.paused) {
                if (!audio.src || audio.src === window.location.href) {
                    reproducirTemaAlAzar(true);
                } else {
                    audio.play().then(() => actualizarUIEstado(true));
                }
            } else {
                audio.pause();
                actualizarUIEstado(false);
            }
        });
    }

    // Botón Siguiente tema al azar
    if (btnNext) {
        btnNext.addEventListener('click', (e) => {
            e.stopPropagation();
            reproducirTemaAlAzar(true);
            showToast(`🎵 Sonando al azar: ${candeCurrentTrack.title}`);
        });
    }

    // Pestañas de filtro de playlist
    tabBtns.forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            tabBtns.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');

            const filter = btn.getAttribute('data-filter') || 'all';
            candeActiveFilter = filter;
            reproducirTemaAlAzar(true);
            showToast(`Cambiando a: ${btn.innerText.trim()}`);
        });
    });

    // Función global para iniciar audio continuo al azar
    window.iniciarMusicaAlAzar = function() {
        if (audio.paused) {
            if (!candeCurrentTrack) {
                reproducirTemaAlAzar(true);
            } else {
                audio.play().then(() => actualizarUIEstado(true)).catch(() => {});
            }
        }
    };

    // Pre-cargar primer tema al azar en espera si ya cargaron los temas
    if (candePlaylistTracks && candePlaylistTracks.length > 0) {
        reproducirTemaAlAzar(false);
    }
}

// Iniciar música en el primer toque de la pantalla (exigencia de navegadores móviles)
document.addEventListener('click', () => {
    if (window.iniciarMusicaAlAzar) window.iniciarMusicaAlAzar();
}, { once: true });
document.addEventListener('touchstart', () => {
    if (window.iniciarMusicaAlAzar) window.iniciarMusicaAlAzar();
}, { once: true });



