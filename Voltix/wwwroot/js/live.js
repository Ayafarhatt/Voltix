/* Voltix: live updates (SignalR). Lezem signalr.min.js ykoun mahmoul abel. */
window.VoltixLive = (function () {
    var THROTTLE_MS = 2000;   // a2sa marra kell 2 sanye la nafs el mante2a (30s push ma byeb2a flicker)

    var handlers = {};
    var timers = {};
    var lastRun = {};

    function on(eventName, fn) {
        (handlers[eventName] = handlers[eventName] || []).push(fn);
    }

    function start() {
        if (!window.signalR) return;

        var connection = new signalR.HubConnectionBuilder()
            .withUrl('/hubs/voltix')
            .withAutomaticReconnect()
            .build();

        ['issuesChanged', 'issueUpdated', 'announcementsChanged', 'usageAlert', 'readingAdded', 'paymentReceived'].forEach(function (name) {
            connection.on(name, function (payload) {
                (handlers[name] || []).forEach(function (fn) { fn(payload); });
            });
        });

        connection.start().catch(function (err) {
            console.warn('Live updates unavailable:', err);
        });
    }

    // "Tap to refresh" iza ma 2dirna njaddid la7alna (mathalan fi radd mektoub)
    function showPill() {
        if (document.getElementById('vxLivePill')) return;
        var btn = document.createElement('button');
        btn.id = 'vxLivePill';
        btn.type = 'button';
        btn.className = 'vx-pill';
        btn.innerHTML = '<i class="bi bi-arrow-clockwise"></i> New updates. Tap to refresh';
        btn.addEventListener('click', function () { location.reload(); });
        document.body.appendChild(btn);
    }

    // Njaddid mante2a (aw 3ada mnatiq) men el safha: njib el safha men jdid w nbaddel bas hal mnatiq.
    // Throttle: iza fi refresh jey, ma nzeed wahed tene (el jey byejib akhir data aslan).
    // Iza fi chi maktoub jowwa el mante2a (textarea), ma nmsa7o: nutla3 el pill badalo.
    function refreshRegion(selector) {
        var selectors = Array.isArray(selector) ? selector : [selector];
        var key = selectors.join('|');
        if (timers[key]) return;

        var wait = Math.max(0, THROTTLE_MS - (Date.now() - (lastRun[key] || 0)));
        timers[key] = setTimeout(function () {
            timers[key] = null;
            lastRun[key] = Date.now();
            doRefresh(selectors);
        }, wait);
    }

    async function doRefresh(selectors) {
        var regions = selectors
            .map(function (s) { return { selector: s, current: document.querySelector(s) }; })
            .filter(function (r) { return r.current; });
        if (!regions.length) return;

        var hasDraft = regions.some(function (r) {
            return Array.prototype.some.call(
                r.current.querySelectorAll('textarea, input[type=text]'),
                function (el) { return el.value && el.value.trim().length > 0; }
            );
        });
        if (hasDraft) { showPill(); return; }

        try {
            var res = await fetch(location.href, { credentials: 'same-origin' });
            if (!res.ok) return;

            var doc = new DOMParser().parseFromString(await res.text(), 'text/html');
            regions.forEach(function (r) {
                var fresh = doc.querySelector(r.selector);
                if (!fresh) return;

                // el charts lezem yetsakkaro abl ma yetshal el canvas (la ma yebqa leak), w yetbanno men jdid ba3do
                document.dispatchEvent(new CustomEvent('vx:before-refresh', { detail: { region: r.current } }));
                r.current.innerHTML = fresh.innerHTML;
                document.dispatchEvent(new CustomEvent('vx:after-refresh', { detail: { region: r.current } }));
            });
        } catch (e) {
            console.warn('Refresh failed', e);
        }
    }

    document.addEventListener('DOMContentLoaded', start);

    return { on: on, refreshRegion: refreshRegion };
})();
