/* Voltix: forms elli btetnafaz bidoun reload (progressive enhancement).
   Lezem live.js ykoun mahmoul abel.

   <form method="post" data-vx-async="#region" data-vx-remove=".vx-notice"> ... </form>
   - data-vx-async:  selector el mante2a elli btetjaddad ba3d el natije (VoltixLive.refreshRegion)
   - data-vx-remove: (ikhtiyari) aqrab 3onsor yetshal fawran, la ma yeb2a fi ta2khir
   Iza fashal el fetch aw ma fi JS: el form byetnafaz 3adi (POST + redirect). */
(function () {
    document.addEventListener('submit', function (e) {
        var form = e.target;
        if (!form || !form.matches || !form.matches('form[data-vx-async]')) return;
        if (form.dataset.vxBusy === '1') { e.preventDefault(); return; }   // double click

        e.preventDefault();
        form.dataset.vxBusy = '1';
        var buttons = form.querySelectorAll('button');
        buttons.forEach(function (b) { b.disabled = true; });

        var region = form.getAttribute('data-vx-async');
        var removeSelector = form.getAttribute('data-vx-remove');

        fetch(form.action, {
            method: 'POST',
            body: new FormData(form),
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'fetch' }
        }).then(function (res) {
            if (!res.ok) throw new Error('HTTP ' + res.status);

            var target = removeSelector ? form.closest(removeSelector) : null;
            if (target) target.remove();
            if (window.VoltixLive && region) VoltixLive.refreshRegion(region);
        }).catch(function () {
            // ay fashal: el tariqa el 3adiye (form.submit ma byetla3 el event tene)
            form.submit();
        });
    });
})();
