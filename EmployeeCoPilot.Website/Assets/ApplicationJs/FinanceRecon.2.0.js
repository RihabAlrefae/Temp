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

function createCustomHeader(data) {
    return {
        'UserProfile': getLoggedInUser()
    };
}


function uploadTABUFile() {

    var header = createCustomHeader();

    let fileInput = document.getElementById("tabuExcelFile");

    if (!fileInput.files.length) {
        alert("Please select at least one file.");
        return;
    }


    let formData = new FormData();


    for (let file of fileInput.files) {
        formData.append("Files", file);
    }

    fetch("https://localhost:7204/FinanceRecon/UploadTABURevenueRT/UploadTABURevenueRT", {
        method: "POST",
        headers: header,
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            document.getElementById("tabuRevenueResult").innerHTML = data.html;

        }).catch(error => console.error("Error:", error));
}

function uploadOfficesFiles() {

    var header = createCustomHeader();

    let fileInput = document.getElementById("officesExcelFile");

    if (!fileInput.files.length) {
        alert("Please select at least one file.");
        return;
    }


    let formData = new FormData();


    for (let file of fileInput.files) {
        formData.append("Files", file);
    }

    fetch("https://localhost:7204/FinanceRecon/UploadOfficesRevenueRT/UploadOfficesRevenueRT", {
        method: "POST",
        headers: header,
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            document.getElementById("officeRevenueResult").innerHTML = data.html;

        }).catch(error => console.error("Error:", error));
}