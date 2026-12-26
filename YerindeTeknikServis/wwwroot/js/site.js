
//var report = (tableId, model) => {
//    try {
//        $('#' + tableId).DataTable({
//            dom: 'Bfrtip',
//            language: {
//       url: 'https://cdn.datatables.net/plug-ins/1.13.1/i18n/tr.json'
//            },
//            buttons: [
//                {
//                    extend: 'copy',
//                    text: model.copyText,
//                    title: model.copyTitle
//                },
//                {
//                    extend: 'excel',
//                    text: model.excelText,
//                    title: model.excelTitle
//                },
//                {
//                    extend: 'pdf',
//                    text: model.pdfText,
//                    orientation: 'landscape',
//                    pageSize: 'A4',
//                    title: model.pdfTitle,
//                    customize: function (doc) {
//                        doc.content[1].table.widths = ['*', '*', '*', '*', '*'];
//                    }
//                },
//                {
//                    extend: 'print',
//                    text: model.printText,
//                    title: model.printTitle
//                }
//            ]
//        });
//    } catch (e) {
//        console.error("DataTable initialization error:", e.message);
//    }
//};




var report = (tableId, model) => {
    try {
        $('#' + tableId).DataTable({
            dom: 'Bfrtip',
            language: {
                url: 'https://cdn.datatables.net/plug-ins/1.13.1/i18n/tr.json'
            },
            buttons: [
                {
                    extend: 'copy',
                    text: model.copyText,
                    title: model.copyTitle
                },
                {
                    extend: 'excel',
                    text: model.excelText,
                    title: model.excelTitle
                },
                {
                    extend: 'pdf',
                    text: model.pdfText,
                    orientation: 'landscape',
                    pageSize: 'A4',
                    title: model.pdfTitle,
                    customize: function (doc) {
                        doc.content[1].table.widths = ['*', '*', '*', '*', '*'];
                    }
                },
                {
                    extend: 'print',
                    text: model.printText,
                    title: model.printTitle
                }
            ]
        });
    } catch (e) {
        console.error("DataTable initialization error:", e.message);
    }
};
