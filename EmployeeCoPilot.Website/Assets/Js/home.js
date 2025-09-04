function copyToUSerExpression(con) {
    document.getElementById('orderText').value = con.innerHTML;
}

function makeDraggable() {
    const container = document.querySelector(".ko");
    function onMouseDrag({ movementX, movementY }) {
        let getContainerStyle = window.getComputedStyle(container);
        let leftValue = parseInt(getContainerStyle.left);
        let topValue = parseInt(getContainerStyle.top);
        container.style.left = `${leftValue + movementX}px`;
        container.style.top = `${topValue + movementY}px`;
    }
    container.addEventListener("mousedown", () => {
        container.addEventListener("mousemove", onMouseDrag);
    });
    document.addEventListener("mouseup", () => {
        container.removeEventListener("mousemove", onMouseDrag);
    });
}

function makeDivDraggable(container) {
    //const container = document.querySelector(".ko");
    function onMouseDrag({ movementX, movementY }) {
        let getContainerStyle = window.getComputedStyle(container);
        let leftValue = parseInt(getContainerStyle.left);
        let topValue = parseInt(getContainerStyle.top);
        container.style.left = `${leftValue + movementX}px`;
        container.style.top = `${topValue + movementY}px`;
    }
    container.addEventListener("mousedown", () => {
        container.addEventListener("mousemove", onMouseDrag);
    });
    document.addEventListener("mouseup", () => {
        container.removeEventListener("mousemove", onMouseDrag);
    });
}

function makeAllDraggable() {
    const containers = document.querySelectorAll(".ko");
    for (i = 0; i < containers.length; i++) {
        makeDivDraggable(containers[i]);
    }
}

function getChartOptions() {

    const ajaxCallMessage = new AjaxCallMessage();
    //const orderContainer = new OrderContainer();
    //orderContainer.OrderExpression = document.getElementById('orderText').value;
    ajaxCallMessage.url = "/Home.aspx/GetChartValue";
   // ajaxCallMessage.data = JSON.stringify({ orderContainer: orderContainer });
    ajaxCallMessage.successCallBack = getChartOptionsResult;
    ajaxCallMessage.failureCallBack = goHomePage;

    performAjaxCall(ajaxCallMessage);
}

async function callExternalGet() {

    $.ajax({
        url: "https://api.restful-api.dev/objects", // Replace with your API endpoint
        method: 'GET',
        async: true,
        success: function (msg) {
            data = msg;
            document.getElementById("div1").innerHTML += "Got 1";
        },
        error: function (xhr, status, error) {
            if (ajaxCallMessage.initFailureCallBack === null)
                //ajaxCallMessage.failureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
            else
                //ajaxCallMessage.initFailureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
        }
    });

    document.getElementById("div1").innerHTML = "Called 1";


}

function getChartOptionsResult(data) {

    document.getElementById("div1").innerHTML = "Got 1";


    //var chart = new ApexCharts(document.querySelector("#chart"), data);
    //chart.render();
}

async function callExternalGet2() {

    $.ajax({
        url: "https://api.restful-api.dev/objects", // Replace with your API endpoint
        method: 'GET',
        async: true,
        success: function (msg) {
            data = msg;
            document.getElementById("div2").innerHTML += "Got 2";
        },
        error: function (xhr, status, error) {
            if (ajaxCallMessage.initFailureCallBack === null)
                //ajaxCallMessage.failureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
            else
                //ajaxCallMessage.initFailureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
        }
    });

    document.getElementById("div2").innerHTML = "Called 2";

}

function getChartOptionsResult2(data) {

    document.getElementById("div2").innerHTML = "Got 2";


    //var chart = new ApexCharts(document.querySelector("#chart"), data);
    //chart.render();
}


async function callExternalGet3() {

    $.ajax({
        url: "https://api.restful-api.dev/objects", // Replace with your API endpoint
        method: 'GET',
        async: true,
        success: function (msg) {
            data = msg;
            document.getElementById("div3").innerHTML += "Got 3";
        },
        error: function (xhr, status, error) {
            if (ajaxCallMessage.initFailureCallBack === null)
                //ajaxCallMessage.failureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
            else
                //ajaxCallMessage.initFailureCallBack(msg);
                //window.location.href = "/Public/Error.aspx"; to be returned
                window.location.href = "/Home";
        }
    });

    document.getElementById("div3").innerHTML = "Called 3";

}

function getChartOptionsResult3(data) {

    document.getElementById("div3").innerHTML = "Got 3";


    //var chart = new ApexCharts(document.querySelector("#chart"), data);
    //chart.render();
}


function buildChart() {
    var options = {
        series: [{
            name: 'PRODUCT A',
            data: [44, 55, 41, 67, 22, 43]
        }, {
            name: 'PRODUCT B',
            data: [13, 23, 20, 8, 13, 27]
        }, {
            name: 'PRODUCT C',
            data: [11, 17, 15, 15, 21, 14]
        }, {
            name: 'PRODUCT D',
            data: [21, 7, 25, 13, 22, 8]
        }],
        chart: {
            type: 'column',
            height: 350,
            stacked: true,
            toolbar: {
                show: true
            },
            zoom: {
                enabled: true
            }
        },
        responsive: [{
            breakpoint: 480,
            options: {
                plotOptions: {
                    bar: {
                        horizontal: false
                    }
                },
                legend: {
                    position: 'bottom',
                    offsetX: -10,
                    offsetY: 0
                }
            }
        }],
        plotOptions: {
            column: {
                horizontal: true,
                borderRadius: 10,
                borderRadiusApplication: 'end', // 'around', 'end'
                borderRadiusWhenStacked: 'last', // 'all', 'last'
                dataLabels: {
                    total: {
                        enabled: true,
                        style: {
                            fontSize: '13px',
                            fontWeight: 900
                        }
                    }
                }
            },
        },
        yaxis: {
            type: 'datetime',
            categories: ['01/01/2011 GMT', '01/02/2011 GMT', '01/03/2011 GMT', '01/04/2011 GMT',
                '01/05/2011 GMT', '01/06/2011 GMT'
            ],
        },
        legend: {
            position: 'right',
            offsetY: 40
        },
        fill: {
            opacity: 1
        }
    };

    var chart = new ApexCharts(document.querySelector("#chart"), options);
    chart.render();


}
