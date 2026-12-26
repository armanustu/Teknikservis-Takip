
        // Global değişkenler
    var modal = null;

    // Sayfa yüklendiğinde
    document.addEventListener('DOMContentLoaded', function() {
        modal = document.getElementById('serviceModal');
    console.log('Sayfa yüklendi, modal element:', modal);
        });

    // Modal açma fonksiyonu
    function openModal() {
        console.log('openModal çalıştı');
    if (modal) {
        modal.style.display = 'block';
    document.body.style.overflow = 'hidden';
    console.log('Modal açıldı');
            } else {
        console.error('Modal element bulunamadı');
    modal = document.getElementById('serviceModal');
    if (modal) {
        modal.style.display = 'block';
    document.body.style.overflow = 'hidden';
                }
            }
        }

    // Modal kapatma fonksiyonu
    function closeModal() {
        console.log('closeModal çalıştı');
    if (modal) {
        modal.style.display = 'none';
    document.body.style.overflow = 'auto';
    console.log('Modal kapatıldı');
            }
        }

    // Modal dışına tıklandığında kapatma
    document.addEventListener('click', function(event) {
            if (modal && event.target === modal) {
        closeModal();
            }
        });

    // ESC tuşu ile modal kapatma
    document.addEventListener('keydown', function(event) {
            if (event.key === 'Escape') {
        closeModal();
            }
        });

    // Buton durumunu değiştirme fonksiyonu
    function toggleButtonLoading(buttonId, isLoading) {
            var button = document.getElementById(buttonId);
    if (!button) return;

    var icon = button.querySelector('.btn-icon');
    var text = button.querySelector('.btn-text');
    var spinner = button.querySelector('.spinner');

    if (isLoading) {
        button.disabled = true;
    if (icon) icon.style.display = 'none';
    if (spinner) spinner.style.display = 'block';
    if (text) text.textContent = buttonId === 'printBtn' ? 'Printing...' : 'Exporting...';
            } else {
        button.disabled = false;
    if (icon) icon.style.display = 'block';
    if (spinner) spinner.style.display = 'none';
    if (text) text.textContent = buttonId === 'printBtn' ? 'Print' : 'Export PDF';
            }
        }

    // Print fonksiyonu
    function printForm() {
        console.log('Print fonksiyonu çalıştı');
    toggleButtonLoading('printBtn', true);

    setTimeout(function() {
                try {
                    var formContent = document.querySelector('.form-container');
    if (!formContent) {
        alert('Form içeriği bulunamadı');
    return;
                    }

    var printContent = formContent.cloneNode(true);

    var printWindow = window.open('', '_blank');
    if (!printWindow) {
        alert('Pop-up engellenmiş olabilir. Lütfen pop-up engelini kaldırın.');
    return;
                    }

    var printHTML = `
    <!DOCTYPE html>
    <html>
        <head>
            <title>Servis Formu - Print</title>
            <style>
                body {
                    margin: 0;
                padding: 20px;
                font-family: Arial, sans-serif;
                font-size: 12px;
                line-height: 1.4;
                                }
                table {
                    border - collapse: collapse;
                width: 100%;
                page-break-inside: avoid;
                                }
                td, th {
                    border: 1px solid #000 !important;
                padding: 4px 6px !important;
                font-size: 11px;
                                }
                .main-title {
                    background - color: blue !important;
                color: white !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .section-title {
                    background - color: #e0e0e0 !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .highlighted-field {
                    background - color: #d0ffc0 !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .logo-area {
                    border: 1px solid #000 !important;
                                }
                textarea {
                    border: 1px solid #000 !important;
                background: white !important;
                                }
                /* Eklenen print stilleri */
                .form-header {
                    display: flex;
                justify-content: space-between;
                align-items: flex-start;
                border-bottom: 1px solid #000;
                padding-bottom: 10px;
                margin-bottom: 20px;
                                }
                .info-table {
                    flex - grow: 1;
                                }
                .logo-area-container {
                    /* print'te absolute konumlandırmayı kaldır */
                    position: static;
                margin-left: 20px; /* isteğe bağlı boşluk */
                                }
            </style>
        </head>
        <body>
            ${printContent.outerHTML}
        </body>
    </html>
    `;

    printWindow.document.write(printHTML);
    printWindow.document.close();

    printWindow.onload = function() {
        printWindow.print();
    setTimeout(function() {
        printWindow.close();
                        }, 1000);
                    };

    console.log('Print işlemi başarılı');
                    
                } catch (error) {
        console.error('Print hatası:', error);
    alert('Print işlemi sırasında hata oluştu: ' + error.message);
                } finally {
        setTimeout(function () {
            toggleButtonLoading('printBtn', false);
        }, 1000);
                }
            }, 500);
        }

    // PDF Export fonksiyonu
    function exportToPDF() {
        console.log('Export PDF fonksiyonu çalıştı');
    toggleButtonLoading('exportBtn', true);

    setTimeout(function() {
                try {
                    var formContent = document.querySelector('.form-container');
    if (!formContent) {
        alert('Form içeriği bulunamadı');
    return;
                    }

    var exportContent = formContent.cloneNode(true);
    var exportWindow = window.open('', '_blank');

    if (!exportWindow) {
        alert('Pop-up engellenmiş olabilir. Lütfen pop-up engelini kaldırın.');
    return;
                    }

    var exportHTML = `
    <!DOCTYPE html>
    <html>
        <head>
            <title>Servis Formu - PDF Export</title>
            <style>
                body {
                    margin: 0;
                padding: 15px;
                font-family: Arial, sans-serif;
                font-size: 11px;
                line-height: 1.3;
                color: #000;
                                }
                .form-container {
                    width: 100%;
                max-width: none;
                                }
                table {
                    border - collapse: collapse;
                width: 100%;
                margin-bottom: 10px;
                                }
                td, th {
                    border: 1px solid #000;
                padding: 3px 5px;
                font-size: 10px;
                vertical-align: top;
                                }
                .main-title {
                    background - color: blue !important; /* PDF için de mavi */
                color: white !important;
                padding: 8px;
                text-align: center;
                font-size: 14px;
                margin-bottom: 15px;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .section-title {
                    background - color: #e0e0e0 !important;
                padding: 5px 10px;
                font-weight: bold;
                margin-top: 15px;
                margin-bottom: 5px;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .highlighted-field {
                    background - color: #d0ffc0 !important;
                -webkit-print-color-adjust: exact;
                print-color-adjust: exact;
                                }
                .logo-area {
                    border: 1px solid #000;
                text-align: center;
                padding: 20px;
                background-color: #f8f8f8;
                                }
                textarea {
                    width: 100%;
                border: 1px solid #000;
                padding: 5px;
                font-family: Arial, sans-serif;
                font-size: 10px;
                background: white;
                resize: none;
                                }
                /* Eklenen PDF export stilleri */
                .form-header {
                    display: flex;
                justify-content: space-between;
                align-items: flex-start;
                border-bottom: 1px solid #000;
                padding-bottom: 10px;
                margin-bottom: 20px;
                                }
                .info-table {
                    flex - grow: 1;
                                }
                .logo-area-container {
                    position: static;
                margin-left: 20px; /* isteğe bağlı boşluk */
                                }
            </style>
        </head>
        <body>
            ${exportContent.outerHTML}
            <script>
                window.addEventListener('load', function() {
                    alert('PDF olarak kaydetmek için Ctrl+P tuşlarına basın ve "PDF olarak kaydet" seçeneğini seçin.');
                window.print();
                                });
            </script>
        </body>
    </html>
    `;

    exportWindow.document.write(exportHTML);
    exportWindow.document.close();

    console.log('Export işlemi başarılı');
                    
                } catch (error) {
        console.error('PDF Export hatası:', error);
    alert('PDF Export işlemi sırasında hata oluştu: ' + error.message);
                } finally {
        setTimeout(function () {
            toggleButtonLoading('exportBtn', false);
        }, 1500);
                }
            }, 500);
        }
