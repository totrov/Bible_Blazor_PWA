async function downloadFileFromStream(fileName, contentStreamReference) {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);

    triggerFileDownload(fileName, url);

    URL.revokeObjectURL(url);
}

function triggerFileDownload(fileName, url) {
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
}

function checkOverflow(id) {
    const el = document.getElementById(id);
    var curOverflow = el.style.overflow;

    if (!curOverflow || curOverflow === "visible")
        el.style.overflow = "hidden";

    var isOverflowing = el.clientWidth < el.scrollWidth
        || el.clientHeight < el.scrollHeight;

    el.style.overflow = curOverflow;
    return isOverflowing;
}

// Resolves to false when there is no new version; otherwise activates it and reloads the page.
async function updateApp() {
    const registration = await navigator.serviceWorker.getRegistration();
    if (!registration) return false;

    await registration.update();

    const worker = registration.installing || registration.waiting;
    if (!worker) return false;

    await new Promise((resolve, reject) => {
        const onStateChange = () => {
            if (worker.state === 'installed') worker.postMessage('SKIP_WAITING');
            else if (worker.state === 'activated') resolve();
            else if (worker.state === 'redundant') reject(new Error('Service worker update failed'));
        };
        worker.addEventListener('statechange', onStateChange);
        onStateChange();
    });

    location.reload();
    return true;
}

function registerInteropObject(dotNetObjectReference) {
    window.interopObject = dotNetObjectReference;
}

//scroll tracking. Commented now as not used
//$.fn.scrollEnd = function (callback, timeout) {
//    $(this).on('scroll', function () {
//        var $this = $(this);
//        if ($this.data('scrollTimeout')) {
//            clearTimeout($this.data('scrollTimeout'));
//        }
//        $this.data('scrollTimeout', setTimeout(callback, timeout));
//    });
//};

//$(window).scrollEnd(function () {
//    var interactionPanelBottom = document.getElementById('InteractionPanelBottom');
//    if (interactionPanelBottom) {
//        if ($(window).scrollTop() + $(window).height() >= $(document).height() - interactionPanelBottom.offsetHeight) {
//            window.interopObject.invokeMethod("FireVoidEvent", "TurnOverRequired"); 
//        };
//    }
//    else {
//        var interactionPanelTop = document.getElementById('InteractionPanelTop');
//        if (interactionPanelTop) {
//            if ($(window).scrollTop() <= interactionPanelTop.offsetHeight) {
//                window.interopObject.invokeMethod("FireVoidEvent", "TurnOverRequired");
//            };
//        }
//    }


//}, 250);