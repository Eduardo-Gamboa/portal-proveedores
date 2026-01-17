function timerInactive(dotnetHelper) {
    var timer;
    clearTimeout(timer);
    timer = setInterval(refresToken, 270000);
    function refresToken() {
        dotnetHelper.invokeMethodAsync("RefresToken");
    }
}

function downloadExcelFile(base64Data, fileName) {
    downloadFile('vnd.openxmlformats-officedocument.spreadsheetml.sheet', base64Data, fileName);
}

function downloadPdfFile(base64Data, fileName) {
    downloadFile('pdf', base64Data, fileName);
}

function downloadFile(application,base64Data, fileName) {
    const linkSource = `data:application/${application};base64,${base64Data}`;
    const downloadLink = document.createElement("a");
    downloadLink.href = linkSource;
    downloadLink.download = fileName;
    downloadLink.click();
}