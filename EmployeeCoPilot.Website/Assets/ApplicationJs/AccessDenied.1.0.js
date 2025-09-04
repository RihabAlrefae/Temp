function beginFormInit(data) {

    //populate the content html
    document.getElementById('mainContent').innerHTML = data.contentHTML;
}

function uploadFile() {
    let fileInput = document.getElementById("excelFile");
    if (!fileInput.files.length) {
        alert("Please select a file.");
        return;
    }

    let formData = new FormData();
    formData.append("file", fileInput.files[0]);

    fetch("https://localhost:7204/FinanceRecon/UploadExcel/UploadExcel", {
        method: "POST",
        body: formData
    })
        .then(response => response.json())
        .then(data => console.log("File uploaded successfully", data))
        .catch(error => console.error("Error:", error));

}   


function uploadMultipleFiles() {
    let fileInput = document.getElementById("excelFiles");
    let dateInput = document.getElementById("uploadDate");

    if (!fileInput.files.length) {
        alert("Please select at least one file.");
        return;
    }

    if (!dateInput.value) {
        alert("Please select a date.");
        return;
    }

    let formData = new FormData();
    formData.append("UploadDate", dateInput.value);

    for (let file of fileInput.files) {
        formData.append("Files", file);
    }

    fetch("https://localhost:7204/FinanceRecon/UploadMultipleExcels/UploadMultipleExcels", {
        method: "POST",
        body: formData
    })
        .then(response => response.json())
        .then(data => console.log("Files uploaded successfully", data))
        .catch(error => console.error("Error:", error));
}