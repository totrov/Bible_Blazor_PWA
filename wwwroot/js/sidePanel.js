// The side panel is resized by dragging its bar. The size is a share of the screen height kept in a CSS variable,
// so Blazor renders nothing while the bar moves.
window.sidePanel = (function () {
    const storageKey = 'sidePanelSize';
    const middle = 0.5;
    const edge = 0.1;
    const keyStep = 0.05;
    const dragThresholdPx = 6;
    const doubleTapMs = 350;
    const draggingClass = 'side-panel-dragging';
    const root = document.documentElement;

    let share = middle;      // 0 leaves only the bar, 1 takes the whole screen
    let innerShare = middle; // the last size that was not at an edge
    let drag = null;
    let lastTapTime = 0;
    let suppressClick = false;

    function apply(value) {
        share = Math.min(1, Math.max(0, value));
        root.style.setProperty('--panel-share', share);
    }

    function settle(value) {
        apply(value < edge ? 0 : value > 1 - edge ? 1 : value);
        if (share > 0 && share < 1) innerShare = share;
        try {
            localStorage.setItem(storageKey, JSON.stringify({ share, innerShare }));
        } catch { /* The size just will not be remembered. */ }
    }

    function restore() {
        try {
            const saved = JSON.parse(localStorage.getItem(storageKey));
            if (Number.isFinite(saved?.share) && saved.innerShare >= edge && saved.innerShare <= 1 - edge) {
                innerShare = saved.innerShare;
                apply(saved.share);
            }
        } catch { /* Start from the middle. */ }
    }

    const isTop = bar => bar.closest('.side-panel')?.id === 'InteractionPanelTop';

    document.addEventListener('pointerdown', e => {
        const bar = e.target.closest?.('.side-panel-bar');
        if (!bar || !e.isPrimary || e.button !== 0) return;
        drag = {
            bar,
            pointerId: e.pointerId,
            startY: e.clientY,
            startHeight: bar.closest('.side-panel').getBoundingClientRect().height,
            direction: isTop(bar) ? 1 : -1,
            onButton: !!e.target.closest('button'),
            moved: false
        };
    });

    document.addEventListener('pointermove', e => {
        if (!drag || e.pointerId !== drag.pointerId) return;
        const distance = e.clientY - drag.startY;
        if (!drag.moved) {
            if (Math.abs(distance) < dragThresholdPx) return;
            drag.moved = true;
            drag.bar.setPointerCapture(e.pointerId);
            root.classList.add(draggingClass);
        }
        apply((drag.startHeight + distance * drag.direction) / window.innerHeight);
    });

    function finish(e) {
        if (!drag || e.pointerId !== drag.pointerId) return;
        const { moved, onButton } = drag;
        drag = null;
        if (moved) {
            root.classList.remove(draggingClass);
            settle(share);
            // A drag may start on a button of the bar and must not press it.
            suppressClick = true;
            setTimeout(() => suppressClick = false, 50);
            lastTapTime = 0;
        } else if (!onButton && e.type === 'pointerup') {
            const now = performance.now();
            const isDoubleTap = lastTapTime && now - lastTapTime < doubleTapMs;
            lastTapTime = isDoubleTap ? 0 : now;
            if (isDoubleTap) settle(middle);
        }
    }
    document.addEventListener('pointerup', finish);
    document.addEventListener('pointercancel', finish);

    window.addEventListener('click', e => {
        if (!suppressClick) return;
        suppressClick = false;
        e.stopPropagation();
        e.preventDefault();
    }, true);

    document.addEventListener('keydown', e => {
        if (!e.target.matches?.('.side-panel-grip') || (e.key !== 'ArrowUp' && e.key !== 'ArrowDown')) return;
        e.preventDefault();
        const step = (e.key === 'ArrowDown' ? keyStep : -keyStep) * (isTop(e.target) ? 1 : -1);
        // From an edge the first step has to leave the sticky zone.
        const next = share === 0 && step > 0 ? edge : share === 1 && step < 0 ? 1 - edge : share + step;
        settle(next);
    });

    restore();

    return {
        // New content must not open in a panel that is dragged out of sight.
        reveal: isMainPanel => {
            if (share === (isMainPanel ? 1 : 0)) settle(innerShare);
        }
    };
})();
