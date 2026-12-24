/* ============================================================
   DocumentenCentrum — document-center.js
   Afhankelijkheden: jQuery, Bootstrap 5
   ============================================================ */

(function ($) {
    'use strict';

    /* ── Bulk selection ──────────────────────────────────────── */

    var DC = window.DC = window.DC || {};

    DC.initBulkSelect = function () {
        var $checkAll = $('#checkAll');
        var $bar = $('#bulkActionBar');
        var $label = $('#bulkCountLabel');
        var $idsField = $('#bulkIds');

        function getChecked() {
            return $('.js-row-check:checked');
        }

        function updateBar() {
            var $checked = getChecked();
            var count = $checked.length;

            if (count > 0) {
                $bar.removeClass('d-none').addClass('d-flex');
                $label.text(count + ' geselecteerd');
                var ids = $checked.map(function () { return this.value; }).get().join(',');
                $idsField.val(ids);
            } else {
                $bar.addClass('d-none').removeClass('d-flex');
                $idsField.val('');
            }

            var total = $('.js-row-check').length;
            if ($checkAll.length) {
                $checkAll.prop('indeterminate', count > 0 && count < total);
                $checkAll.prop('checked', count > 0 && count === total);
            }
        }

        $checkAll.on('change', function () {
            $('.js-row-check').prop('checked', this.checked);
            updateBar();
        });

        $(document).on('change', '.js-row-check', updateBar);

        // Klikbare rijen
        $(document).on('click', '.js-doc-row', function (e) {
            if ($(e.target).closest('.js-no-row-click').length) return;
            var href = $(this).data('href');
            if (href) window.location.href = href;
        });
    };

    /* ── Bulk actie forms ────────────────────────────────────── */

    DC.initBulkForms = function () {
        $('#btnBulkApprove').on('click', function () {
            var ids = $('#bulkIds').val();
            if (!ids) { alert('Geen documenten geselecteerd.'); return; }
            var notes = prompt('Optionele opmerking (enter voor geen):') || '';
            $('#bulkApproveIdsInput').val(ids);
            $('#bulkApproveNotesInput').val(notes);
            $('#formBulkApprove').submit();
        });

        $('#btnBulkReject').on('click', function () {
            var ids = $('#bulkIds').val();
            if (!ids) { alert('Geen documenten geselecteerd.'); return; }
            var notes = prompt('Reden voor afkeuring (verplicht):');
            if (notes === null) return;
            $('#bulkRejectIdsInput').val(ids);
            $('#bulkRejectNotesInput').val(notes);
            $('#formBulkReject').submit();
        });
    };

    /* ── Toewijzen modal ─────────────────────────────────────── */

    DC.initAssignModal = function () {
        $(document).on('click', '.js-btn-assign', function (e) {
            e.stopPropagation();
            var id = $(this).data('id');
            $('#assignInvoiceId').val(id);
            var modal = new bootstrap.Modal(document.getElementById('assignModal'));
            modal.show();
        });

        // Gebruikersfilter in modal
        $('#assignUserSearch').on('input', function () {
            var q = $(this).val().toLowerCase();
            $('#assignUserList .dc-user-item').each(function () {
                var name = $(this).data('name').toLowerCase();
                $(this).toggle(name.indexOf(q) >= 0);
            });
        });

        // Gebruikerskeuze
        $(document).on('click', '.dc-user-item', function () {
            var userId = $(this).data('id');
            var userName = $(this).data('name');
            $('#assignUserId').val(userId);
            $('#assignUserName').val(userName);
            $('.dc-user-item').removeClass('active');
            $(this).addClass('active');
            $('#assignSelectedName').text(userName);
        });
    };

    /* ── Upload modal ────────────────────────────────────────── */

    DC.initUploadModal = function () {
        var $dropzone = $('.dc-dropzone');
        var $fileInput = $('#uploadFileInput');
        var $fileName = $('#uploadFileName');

        $dropzone.on('click', function () { $fileInput.trigger('click'); });

        // Een Peppol-bestand (.xml) bevat alle gegevens: de handmatige velden zijn dan niet nodig.
        function toonUblModus(files) {
            var isUbl = Array.prototype.some.call(files || [], function (f) { return /\.xml$/i.test(f.name); });
            $('#uploadModal [data-ubl-optioneel]').prop('required', !isUbl);
            $('#uploadModal .dc-ubl-hint').toggleClass('d-none', !isUbl);
            $('#uploadModal .dc-ubl-handmatig').toggleClass('d-none', isUbl);
            if (isUbl) kiesFacturatiebedrijfUitUbl(files);
        }

        // Leest uit het UBL-bestand aan wie de factuur gericht is en kiest dat facturatiebedrijf meteen.
        function kiesFacturatiebedrijfUitUbl(files) {
            var xml = Array.prototype.find.call(files || [], function (f) { return /\.xml$/i.test(f.name); });
            var $select = $('#uploadModal select[name="issuerCompanyId"]');
            var $melding = $('#uploadModal .dc-ubl-bedrijf');
            if (!xml || !$select.length) return;
            $melding.removeClass('text-danger text-success').text('Facturatiebedrijf wordt gelezen…');
            var fd = new FormData();
            fd.append('bestand', xml);
            fd.append('__RequestVerificationToken', $('#uploadModal input[name="__RequestVerificationToken"]').val());
            fetch('/DocumentenCentrum/UblFacturatiebedrijf', { method: 'POST', body: fd, credentials: 'same-origin' })
                .then(function (r) { return r.json(); })
                .then(function (d) {
                    if (d && d.gevonden) {
                        $select.val(String(d.id));
                        $melding.addClass('text-success').text('Facturatiebedrijf uit het bestand: ' + d.naam);
                    } else {
                        $melding.addClass('text-danger').text((d && d.reden ? d.reden + ' ' : '') + 'Kies het facturatiebedrijf zelf.');
                    }
                })
                .catch(function () { $melding.text(''); });
        }

        $fileInput.on('change', function () {
            var file = this.files[0];
            toonUblModus(this.files);
            if (file) {
                $fileName.text(Array.prototype.map.call(this.files, function (f) { return f.name; }).join(', '));
                $dropzone.addClass('has-file');
                $dropzone.find('.dc-dz-icon').hide();
                $dropzone.find('.dc-dz-label').text('Bestand geselecteerd');
            }
        });

        $dropzone.on('dragover', function (e) {
            e.preventDefault();
            $(this).addClass('drag-over');
        }).on('dragleave', function () {
            $(this).removeClass('drag-over');
        }).on('drop', function (e) {
            e.preventDefault();
            $(this).removeClass('drag-over');
            var dropped = e.originalEvent.dataTransfer.files;
            if (dropped && dropped.length) {
                var dt = new DataTransfer();
                Array.prototype.forEach.call(dropped, function (f) { dt.items.add(f); });
                $fileInput[0].files = dt.files;
                toonUblModus(dt.files);
                $fileName.text(Array.prototype.map.call(dt.files, function (f) { return f.name; }).join(', '));
            }
        });
    };

    /* ── Cost context toggle (detail) ────────────────────────── */

    DC.initCostContextToggle = function () {
        function showPanel(ctx) {
            $('.dc-ctx-panel').hide();
            $('.dc-ctx-panel[data-ctx="' + ctx + '"]').show();
            $('.dc-ctx-btn').removeClass('active');
            $('.dc-ctx-btn[data-ctx="' + ctx + '"]').addClass('active');
        }

        var initial = $('#costContextCurrent').val() || 'Unknown';
        showPanel(initial);

        $(document).on('click', '.dc-ctx-btn', function () {
            showPanel($(this).data('ctx'));
        });
    };

    /* ── Attachment switcher (detail) ────────────────────────── */

    DC.initAttachmentSwitcher = function () {
        $(document).on('click', '.dc-att-thumb', function () {
            var url = $(this).data('url');
            if (!url) return;
            $('#mainAttachmentFrame').attr('src', url);
            $('.dc-att-thumb').removeClass('active');
            $(this).addClass('active');
        });
    };

    /* ── Sticky action bar padding ───────────────────────────── */

    DC.initStickyBar = function () {
        var $bar = $('.dc-sticky-bar');
        if (!$bar.length) return;
        $('body').css('padding-bottom', $bar.outerHeight() + 16 + 'px');
    };

    /* ── Initialiseer alles op DOMContentLoaded ──────────────── */

    $(function () {
        if ($('#documentsTable').length) {
            DC.initBulkSelect();
            DC.initBulkForms();
            DC.initAssignModal();
            DC.initUploadModal();
        }
        if ($('.dc-cost-context-toggle').length) {
            DC.initCostContextToggle();
        }
        if ($('.dc-att-thumb').length) {
            DC.initAttachmentSwitcher();
        }
        if ($('.dc-sticky-bar').length) {
            DC.initStickyBar();
            DC.initAssignModal();
        }
    });

}(jQuery));
