const webAPIURL = "https://localhost:7204/";
const defaultChart = {
    type: 'bar',
    data: {
        labels: [],
        datasets: [{
            label: '# of Votes',
            data: [],
            borderWidth: 1
        }]
    },
    options: {
        scales: {
            y: {
                beginAtZero: true
            }
        }
    }
};

const dataSetDef = {
    label: '# of Votes',
    data: [],
    borderWidth: 1
};

var appexSeriesDef = {
    name: '',
    data: []
};

class appexSeries {
    name = '';
    data = [];
};

class CardFilter {
    filterCode = "";
    filterValue = "";
    commonRequestMessage = "";
}

function getSeriesDef() {
    return {
        name: '',
        data: []
    };

}

function renderColumnChart(chartDivId, series, categories, stacked, horizontal) {

    var height = 250;
    if (horizontal) {
        height = 500;
    }
    var options = {
        series: series,
        chart: {
            type: 'bar',
            height: height,
            stacked: stacked,
            toolbar: {
                show: false
            },
            zoom: {
                enabled: false
            }
        },
        responsive: [{
            breakpoint: 480,
            options: {
                legend: {
                    position: 'bottom',
                    offsetX: -10,
                    offsetY: 0
                }
            }
        }],
        plotOptions: {
            bar: {
                horizontal: horizontal,
                borderRadius: 5,
                borderRadiusApplication: 'end', // 'around', 'end'
                borderRadiusWhenStacked: 'last', // 'all', 'last'
                dataLabels: {
                    total: {
                        enabled: true,
                        formatter: function (val, opt) {
                            return simplifyNumberString(val)
                            //return "100"
                        },
                        style: {
                            fontSize: '14px',
                            fontWeight: 700
                        },
                    },
                }
            },
        },
        xaxis: {
            type: 'time',
            categories: categories,

        },
        legend: {
            position: 'bottom',

            fontSize: '16px',
            fontWeight: 900
        },

        fill: {
            opacity: 0.8
        },
        //colors: [function ({ value, seriesIndex, w }) {
        //    if (value >100) {
        //        return '#4fd996'
        //    } else {
        //        return '#4f78d9'
        //    }
        //}, function ({ value, seriesIndex, w }) {
        //    if (value < 0) {
        //        return '#d94f8b'
        //    } else {
        //        return '#4fd996'
        //    }
        //}]
    };

    var chart = new ApexCharts(document.querySelector("#" + chartDivId), options);
    chart.render();
}

function createHeader(data) {
    return {
        'Content-Type': 'application/json',
        'UserProfile': getLoggedInUser()
    };
}

function getWorkspacesList() {

    const cardBuilderRequest = {
        commonRequestMessage: ""
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/GetWorkspacesList', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => response.json())
        .then(data => {

            var workspacesList = document.getElementById('workspacesList');
            workspacesList.innerHTML = data.commonResponseMessage;

            getWorkspaceByCode('CoPilotWorkspace');
        })
        .catch(error => console.log('Error:', error));
}

function prepareData(data) {
    data.clientId = getLoggedInUser();
    return data;
}

function getWorkspaceByCode(workspaceCode) {

    const cardBuilderRequest = {
        commonRequestMessage: workspaceCode
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/GetWorkspaceByCode', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => response.json())

        .then(data => {
            var workspace = document.getElementById('workspace');
            workspace.innerHTML = data.commonResponseMessage;

            if (workspaceCode == "CoPilotWorkspace") {
                const myText = "كيف يمكنني مساعدتك في إتخاذ قرارك؟";
                typeWriter(myText, "coPilotHelp", 30); // 100ms delay between each character
            }
            else {
                populateCard();
            }
        })
        .catch(error => console.log('Error:', error));
}

function fecthCardHTML(cardCode) {
    var filters = [];


    if (document.getElementById('lblDuration') != null) {
        var dateFilter = new CardFilter();

        dateFilter.filterCode = "DURATION";
        dateFilter.filterValue = document.getElementById('lblDuration').innerHTML;
        dateFilter.commonRequestMessage = "";
        filters.push(dateFilter);
    }
    //CHECK IF CARD DIV HAS FILTERS


    const subCardDiv = document.querySelector('[data-card="' + cardCode + '"]');

    if (subCardDiv != null && subCardDiv.attributes["data-card-filters"] != null) {
        var subFilter = new CardFilter();

        subFilter.filterCode = "SUB_FILTER_CODE";
        subFilter.filterValue = subCardDiv.attributes["data-card-filters"].value;
        subFilter.commonRequestMessage = "";

        filters.push(subFilter);
    }

    var groupByCode = "";
    if (subCardDiv != null && subCardDiv.attributes["data-card-groupby"] != null) {
        groupByCode = subCardDiv.attributes["data-card-groupby"].value;
    }

    var filtersToHide = "";
    if (subCardDiv != null && subCardDiv.attributes["data-card-filter-hide"] != null) {
        filtersToHide = subCardDiv.attributes["data-card-filter-hide"].value;
    }

    const cardBuilderRequest = {
        cardCode: cardCode,
        filtersData: filters,
        groupByCode: groupByCode,
        filtersToHide: filtersToHide,
        commonRequestMessage: ""
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/BuildCardByCode', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => {
            if (!response.ok) {
                // Parse the error message from the response body

                var loadingDiv = document.getElementById('loadingDiv');
                loadingDiv.remove();  // Removes the div from the DOM

                var loadingTextDiv = document.getElementById('loadingText');
                loadingTextDiv.remove();  // Removes the div from the DOM

                return response.json().then(error => {
                    throw new Error(error.errorCodes);
                });
            }
            return response.json(); // Process the success response
        })
        .then(data => {

            //var workspacesList = document.getElementById('workspacesList');

            const cardDiv = document.querySelector('[data-card="' + cardCode + '"]');

            cardDiv.innerHTML = data.cardHTML;

            pieChartElements = cardDiv.querySelectorAll('[data-PieChart]');
            pieChartElements.forEach(pieChartelement => {
                const divId = pieChartelement.attributes["id"].value;
                //renderBigChart(divId);
            });

            dataBarchartCards = cardDiv.querySelectorAll('[data-barchart-card]');
            dataBarchartCards.forEach(dataBarchartCard => {
                const divId = dataBarchartCard.attributes["id"].value;
                renderColumnChart(divId, data.chartSeries, data.categories, data.stacked, data.horizontal);
            });

            dataSubCardElements = cardDiv.querySelectorAll('[data-card]');
            dataSubCardElements.forEach(dataSubCardElement => {
                const cardCode = dataSubCardElement.attributes["data-card"].value;
                fecthCardHTML(cardCode);
            });



        })
        .catch(error => {
            const errorsMessages = error.message.split(',');
            processErrorMessage(errorsMessages);
        });
}

function refreshFecthCardHTML(cardCode) {
    var filters = [];


    if (document.getElementById('lblDuration') != null) {
        var dateFilter = new CardFilter();

        dateFilter.filterCode = "DURATION";
        dateFilter.filterValue = document.getElementById('lblDuration').innerHTML;
        dateFilter.commonRequestMessage = "";
        filters.push(dateFilter);
    }
    //CHECK IF CARD DIV HAS FILTERS


    const subCardDiv = document.querySelector('[data-refresh-card="' + cardCode + '"]');

    if (subCardDiv != null && subCardDiv.attributes["data-card-filters"] != null) {
        var subFilter = new CardFilter();

        subFilter.filterCode = "SUB_FILTER_CODE";
        subFilter.filterValue = subCardDiv.attributes["data-card-filters"].value;
        subFilter.commonRequestMessage = "";

        filters.push(subFilter);
    }

    var groupByCode = "";
    if (subCardDiv != null && subCardDiv.attributes["data-card-groupby"] != null) {
        groupByCode = subCardDiv.attributes["data-card-groupby"].value;
    }

    var aggByCode = "";
    if (subCardDiv != null && subCardDiv.attributes["data-card-aggby"] != null) {
        aggByCode = subCardDiv.attributes["data-card-aggby"].value;
    }

    var orderDefinition = "";
    if (subCardDiv != null && subCardDiv.attributes["order"] != null) {
        orderDefinition = subCardDiv.attributes["order"].value;
    }

    const cardBuilderRequest = {
        cardCode: cardCode,
        filtersData: filters,
        groupByCode: groupByCode,
        aggByCode: aggByCode,
        orderDefinition: orderDefinition,
        commonRequestMessage: ""
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/BuildCardByCode', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => {
            if (!response.ok) {
                // Parse the error message from the response body

                var loadingDiv = document.getElementById('loadingDiv');
                loadingDiv.remove();  // Removes the div from the DOM

                var loadingTextDiv = document.getElementById('loadingText');
                loadingTextDiv.remove();  // Removes the div from the DOM

                return response.json().then(error => {
                    throw new Error(error.errorCodes);
                });
            }
            return response.json(); // Process the success response
        })
        .then(data => {

            //var workspacesList = document.getElementById('workspacesList');

            const cardDiv = document.querySelector('[data-refresh-card="' + cardCode + '"]');
            //clear the attributes
            while (cardDiv.attributes.length > 0) {
                cardDiv.removeAttribute(cardDiv.attributes[0].name);
            }

            cardDiv.innerHTML = data.cardHTML;

            pieChartElements = cardDiv.querySelectorAll('[data-PieChart]');
            pieChartElements.forEach(pieChartelement => {
                const divId = pieChartelement.attributes["id"].value;
                //renderBigChart(divId);
            });

            dataBarchartCards = cardDiv.querySelectorAll('[data-barchart-card]');
            dataBarchartCards.forEach(dataBarchartCard => {
                const divId = dataBarchartCard.attributes["id"].value;
                renderColumnChart(divId, data.chartSeries, data.categories, data.stacked, data.horizontal);
            });

            dataSubCardElements = cardDiv.querySelectorAll('[data-card]');
            dataSubCardElements.forEach(dataSubCardElement => {
                const cardCode = dataSubCardElement.attributes["data-card"].value;
                fecthCardHTML(cardCode);
            });

        })
        .catch(error => {
            const errorsMessages = error.message.split(',');
            processErrorMessage(errorsMessages);
        });
}

function matchOrder() {
    orderText = document.getElementById('orderText').value;

    if (orderText != "") {
        document.getElementById('btnExecuteOrder').removeAttribute("disabled");
    }
    else {
        if (document.getElementById('btnExecuteOrder').attributes["disabled"] == null)
            document.getElementById('btnExecuteOrder').setAttribute("disabled", "true");
    }
    const orderContainerRequest = {
        orderCode: "",
        parentOrderExpression: "",
        orderExpression: orderText,
        commonRequestMessage: ""
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/MatchOrder', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(orderContainerRequest))
    })
        .then(response => response.json())
        .then(data => {

            document.getElementById("nextOrders").innerHTML = data.cardHTML.replaceAll("\"", "");

        })
        .catch(error => console.log('Error:', error));
}


function executeOrder() {
    clearToastMessages();
    orderText = document.getElementById('orderText').value;

    if (orderText == "")
        return;

    const orderContainerRequest = {
        orderCode: "",
        parentOrderExpression: "",
        orderExpression: orderText,
        commonRequestMessage: ""
    };


    if (document.getElementById("firstTime").innerHTML == "1") {
        document.getElementById("coPilotResult").innerHTML = "";
        document.getElementById("firstTime").innerHTML = "0";
        document.getElementById("coPilotMessage").innerHTML = "";
    }

    document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML + "<div class='orderDiv m-2 p-2 text-gray fs-5 fw-bold'>" + orderText + "</div>";

    document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML +
        "<div id='loadingDiv' class='card border border-info m-2'><div class='card-body'><div class='demo-inline-spacing text-center'> <div class='spinner-grow text-success' role='status'> <span class='visually-hidden'>Loading...</span> </div> <div class='spinner-grow text-danger' role='status'> <span class='visually-hidden'>Loading...</span> </div> <div class='spinner-grow text-warning' role='status'> <span class='visually-hidden'>Loading...</span> </div> </div></div></div>";

    document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML + "<div id='loadingText' class='card border border-primary text-gray fs-6 w-100'></div>";

    const myText = "جاري العمل على تجهيز البيانات المطلوبة...يمكنني العمل على أوامر أخرى في نفس الوقت";
    typeWriter(myText, "loadingText", 30); // 100ms delay between each character

    var header = createHeader();


    fetch(webAPIURL + 'UIBuilder/ExecuteOrder', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(orderContainerRequest))
    })
        .then(response => {
            if (!response.ok) {
                // Parse the error message from the response body

                var loadingDiv = document.getElementById('loadingDiv');
                loadingDiv.remove();  // Removes the div from the DOM

                var loadingTextDiv = document.getElementById('loadingText');
                loadingTextDiv.remove();  // Removes the div from the DOM

                return response.json().then(error => {
                    throw new Error(error.errorCodes);
                });
            }
            return response.json(); // Process the success response
        })
        .then(data => {

            document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML + data.cardHTML;

            const tempDiv = document.createElement('div');
            tempDiv.innerHTML = data.cardHTML;

            dataBarchartCards = tempDiv.querySelectorAll('[data-barchart-card]');
            dataBarchartCards.forEach(dataBarchartCard => {
                const divId = dataBarchartCard.attributes["id"].value;
                renderColumnChart(divId, data.chartSeries, data.categories, data.stacked, data.horizontal);
            });

            pieChartElements = tempDiv.querySelectorAll('[data-PieChart]');
            pieChartElements.forEach(pieChartelement => {
                const divId = pieChartelement.attributes["id"].value;
                renderSmallChart(divId);
            });

            dataSubCardElements = tempDiv.querySelectorAll('[data-card]');
            dataSubCardElements.forEach(dataSubCardElement => {
                const cardCode = dataSubCardElement.attributes["data-card"].value;
                fecthCardHTML(cardCode);
            });

            var loadingDiv = document.getElementById('loadingDiv');
            loadingDiv.remove();  // Removes the div from the DOM

            var loadingTextDiv = document.getElementById('loadingText');
            loadingTextDiv.remove();  // Removes the div from the DOM

        })
        .catch(error => {
            const errorsMessages = error.message.split(',');
            processErrorMessage(errorsMessages);
        });
}

function processErrorMessage(errorsMessages) {

    var errorMessageToast = document.getElementById("errorMessageToast");

    for (index = 0; index < errorsMessages.length; index++) {
        errorMessageToast.innerHTML += "<p>" + errorsMessages[index] + "</p>";
    }

    showToast();
}

function executeSubOrder(orderId, subOrderCode) {
    var parentOrderExpression = document.querySelector("[orderid='" + orderId + "']").attributes["order"].value;

    //var parentOrderExpression = document.getElementById(orderId).attributes["order"].value;

    orderText = document.getElementById('orderText').value;
    const orderContainerRequest = {
        orderCode: subOrderCode,
        parentOrderExpression: parentOrderExpression,
        orderExpression: "",
        commonRequestMessage: ""
    };


    if (document.getElementById("firstTime").innerHTML == "1") {
        document.getElementById("coPilotResult").innerHTML = "";
        document.getElementById("firstTime").innerHTML = "0";
    }

    document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML +
        "<div id='loadingDiv' class='card border border-info m-2'><div class='card-body'><div class='demo-inline-spacing'> <div class='spinner-grow' role='status'> <span class='visually-hidden'>Loading...</span> </div> <div class='spinner-grow text-primary' role='status'> <span class='visually-hidden'>Loading...</span> </div> <div class='spinner-grow text-secondary' role='status'> <span class='visually-hidden'>Loading...</span> </div> </div></div></div>";

    document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML + "<div id='loadingText' class='card border border-primary text-gray fs-6 w-50'></div>";

    var header = createHeader();


    fetch(webAPIURL + 'UIBuilder/ExecuteOrder', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(orderContainerRequest))
    })
        .then(response => {
            if (!response.ok) {
                // Parse the error message from the response body

                var loadingDiv = document.getElementById('loadingDiv');
                loadingDiv.remove();  // Removes the div from the DOM

                var loadingTextDiv = document.getElementById('loadingText');
                loadingTextDiv.remove();  // Removes the div from the DOM

                return response.json().then(error => {
                    throw new Error(error.errorCodes);
                });
            }
            return response.json(); // Process the success response
        })
        .then(data => {

            document.getElementById("coPilotResult").innerHTML = document.getElementById("coPilotResult").innerHTML + data.cardHTML;

            const tempDiv = document.createElement('div');
            tempDiv.innerHTML = data.cardHTML;

            dataBarchartCards = tempDiv.querySelectorAll('[data-barchart-card]');
            dataBarchartCards.forEach(dataBarchartCard => {
                const divId = dataBarchartCard.attributes["id"].value;
                renderColumnChart(divId, data.chartSeries, data.categories, data.stacked, data.horizontal);
            });

            pieChartElements = tempDiv.querySelectorAll('[data-PieChart]');
            pieChartElements.forEach(pieChartelement => {
                const divId = pieChartelement.attributes["id"].value;
                //renderBigChart(divId);
            });

            dataSubCardElements = tempDiv.querySelectorAll('[data-card]');
            dataSubCardElements.forEach(dataSubCardElement => {
                const cardCode = dataSubCardElement.attributes["data-card"].value;
                fecthCardHTML(cardCode);
            });

            var div = document.getElementById('loadingDiv');
            div.remove();  // Removes the div from the DOM

            var loadingTextDiv = document.getElementById('loadingText');
            loadingTextDiv.remove();  // Removes the div from the DOM

        })
        .catch(error => {
            const errorsMessages = error.message.split(',');
            processErrorMessage(errorsMessages);
        });
}

function copyToUSerExpression(orderText) {
    document.getElementById('orderText').value = orderText.innerHTML;
}

function fecthBarChartCardHTML(cardCode) {

    var dateFilter = new CardFilter();

    dateFilter.filterCode = "DURATION";
    dateFilter.filterValue = document.getElementById('lblDuration').innerHTML;
    dateFilter.commonRequestMessage = "";

    var filters = [];
    filters.push(dateFilter);

    const cardBuilderRequest = {
        cardCode: cardCode,
        filtersData: filters,
        commonRequestMessage: ""
    };

    var header = createHeader();


    fetch(webAPIURL + 'UIBuilder/BuildBarChartCardByCode', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => response.json())
        .then(data => {

            //var workspacesList = document.getElementById('workspacesList');

            const cardDiv = document.querySelector('[data-barchart-card="' + cardCode + '"]');
            renderStackedColumnChart(cardDiv.id, data.chartSeries, data.categories);
        })
        .catch(error => console.log('Error:', error));
}

function populateCard() {
    const elements = document.querySelectorAll('[data-card]');

    elements.forEach(element => {
        const cardCode = element.attributes["data-card"].value;
        fecthCardHTML(cardCode);
    });
}

function populateBarChartCard() {
    const elements = document.querySelectorAll('[data-barchart-card]');

    elements.forEach(element => {
        const cardCode = element.attributes["data-barchart-card"].value;
        fecthBarChartCardHTML(cardCode);
    });
}

function renderBigChart(controlId) {
    let cardColor, headingColor, axisColor, shadeColor, borderColor;

    cardColor = '#fff';
    headingColor = '#566a7f';
    axisColor = '#a1acb8';
    borderColor = '#eceef1';
    const value = document.getElementById(controlId).attributes["data-value"].value;


    const weeklyExpensesEl = document.querySelector('#' + controlId),
        weeklyExpensesConfig = {
            series: [value],
            chart: {
                width: 90,
                height: 90,
                type: 'radialBar'
            },
            plotOptions: {
                radialBar: {
                    startAngle: 0,
                    endAngle: 360,
                    strokeWidth: '8',
                    hollow: {
                        margin: 2,
                        size: '45%'
                    },
                    track: {
                        strokeWidth: '50%',
                        background: borderColor
                    },
                    dataLabels: {
                        show: true,
                        name: {
                            show: false
                        },
                        value: {
                            formatter: function (val) {
                                return '%' + parseInt(val);
                            },
                            offsetY: 5,
                            color: '#697a8d',
                            fontSize: '16px',
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: 'solid',
                colors: '#566a7f'
            },
            stroke: {
                lineCap: 'round'
            },
            grid: {
                padding: {
                    top: -10,
                    bottom: -15,
                    left: -10,
                    right: -10
                }
            },
            states: {
                hover: {
                    filter: {
                        type: 'none'
                    }
                },
                active: {
                    filter: {
                        type: 'none'
                    }
                }
            }
        };

    if (typeof weeklyExpensesEl !== undefined && weeklyExpensesEl !== null) {
        const weeklyExpenses = new ApexCharts(weeklyExpensesEl, weeklyExpensesConfig);
        weeklyExpenses.render();
    }
}

function renderSmallChart(controlId) {
    let cardColor, headingColor, axisColor, shadeColor, borderColor;

    cardColor = '#fff';
    headingColor = '#566a7f';
    axisColor = '#a1acb8';
    borderColor = '#eceef1';
    const value = document.getElementById(controlId).attributes["data-value"].value;


    const weeklyExpensesEl = document.querySelector('#' + controlId),
        weeklyExpensesConfig = {
            series: [value],
            chart: {
                width: 60,
                height: 60,
                type: 'radialBar'
            },
            plotOptions: {
                radialBar: {
                    startAngle: 0,
                    endAngle: 360,
                    strokeWidth: '8',
                    hollow: {
                        margin: 2,
                        size: '45%'
                    },
                    track: {
                        strokeWidth: '50%',
                        background: borderColor
                    },
                    dataLabels: {
                        show: true,
                        name: {
                            show: false
                        },
                        value: {
                            formatter: function (val) {
                                return '%' + parseInt(val);
                            },
                            offsetY: 5,
                            color: '#697a8d',
                            fontSize: '13px',
                            show: true
                        }
                    }
                }
            },
            fill: {
                type: 'solid',
                colors: '#566a7f'
            },
            stroke: {
                lineCap: 'round'
            },
            grid: {
                padding: {
                    top: -10,
                    bottom: -15,
                    left: -10,
                    right: -10
                }
            },
            states: {
                hover: {
                    filter: {
                        type: 'none'
                    }
                },
                active: {
                    filter: {
                        type: 'none'
                    }
                }
            }
        };

    if (typeof weeklyExpensesEl !== undefined && weeklyExpensesEl !== null) {
        const weeklyExpenses = new ApexCharts(weeklyExpensesEl, weeklyExpensesConfig);
        weeklyExpenses.render();
    }
}

function simplifyNumberString(input) {
    // Check if input is a valid number
    const num = parseFloat(input);
    if (isNaN(num)) {
        return null; // Return null if input is not a number
    }

    // Convert to simplified text
    if (num >= 1e9) {
        return (num / 1e9).toFixed(1) + 'B'; // For billions
    }
    else if (num >= 1e6) {
        return (num / 1e6).toFixed(1) + 'M'; // For millions
    } else if (num >= 1e3) {
        return (num / 1e3).toFixed(1) + 'k'; // For thousands
    } else {
        return num.toString(); // Return as is if less than 1000
    }
}

function setDuration(value) {
    document.getElementById('lblDuration').innerHTML = value;
}


function typeWriter(text, elementId, speed) {
    let i = 0;
    function type() {
        if (i < text.length) {
            if (document.getElementById(elementId) != null) {
                document.getElementById(elementId).innerHTML += text.charAt(i);
            }
            i++;
            setTimeout(type, speed); // Call the function again after the delay
        } else {
            // Optionally, stop cursor blinking after the text is fully typed
            if (document.getElementById(elementId) != null) {
                document.getElementById(elementId).style.borderRight = 'none';
            }
        }
    }
    type();
}

function clearCoPilotResult() {
    document.getElementById("coPilotResult").innerHTML = "";
}


function convertDivToImage(orderId) {
    const cardDiv = document.querySelector('[orderid="' + orderId + '"]');
    html2canvas(cardDiv).then(canvas => {
        const imgData = canvas.toDataURL('image/png'); // Base64 image data
        sendEmail(imgData);
    });
}

function sendEmail(imageData) {

    const cardBuilderRequest = {
        commonRequestMessage: imageData
    };

    var header = createHeader();

    // Send the image data to your backend to send the email
    fetch(webAPIURL + 'Email/SendEmail/SendEmail', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => response.json())
        .then(data => {
            alert("تم إرسال البريد الإلكتروني سيدي!");
        })
        .catch((error) => {
            console.error('Error:', error);
        });
}



function displayTextLoop(textArray, divId) {
    let index = 0;
    const div = document.getElementById(divId);

    // Initial display
    //div.innerHTML = textArray[index];
    typeWriter(textArray[index], div.id, 30); // 100ms delay between each character

    setInterval(() => {
        // Increment index, reset if it goes beyond the array length
        index = (index + 1) % textArray.length;

        // Update div content
        div.innerHTML = "";
        typeWriter(textArray[index], div.id, 30); // 100ms delay between each character
    }, 5000); // 5000 milliseconds = 5 seconds
}

// Example usage:
function setGroupBy(selectedButton, cardId, orderId, groupByCode) {
    //set the selected group by
    document.querySelector("[orderid='" + orderId + "']").setAttribute("data-card-groupby", groupByCode);

    //highlight the selected button
    const groupByButtonsElements = document.querySelectorAll('[button-group-by]');

    groupByButtonsElements.forEach(element => {
        element.setAttribute("class", "badge bg-secondary border border-white");
    });

    selectedButton.setAttribute("class", "badge bg-primary border border-white");

    //refreshFecthCardHTML(cardId);

    document.getElementById("groupByLoading_" + orderId).style.display = "block";

    //populate the aggreations for the selected buttons
    getAggBy(cardId.split('_')[0], groupByCode, orderId);
}

function getAggBy(cardCode, groupByCode, orderId) {
    const AggregationsByGroupByCodeRequest = {
        commonRequestMessage: "",
        groupByCode: groupByCode,
        cardCode: cardCode,
        orderId: orderId
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/GetAggregationsByGroupByCode', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(AggregationsByGroupByCodeRequest))
    })
        .then(response => {
            if (!response.ok) {
                // Parse the error message from the response body

                var loadingDiv = document.getElementById('loadingDiv');
                loadingDiv.remove();  // Removes the div from the DOM

                var loadingTextDiv = document.getElementById('loadingText');
                loadingTextDiv.remove();  // Removes the div from the DOM

                return response.json().then(error => {
                    throw new Error(error.errorCodes);
                });
            }
            return response.json(); // Process the success response
        })
        .then(data => {

            document.getElementById("data-agg-by-buttons_" + orderId).innerHTML = data.commonResponseMessage;
            document.getElementById("groupByLoading_" + orderId).style.display = "none";

        })
        .catch(error => {
            const errorsMessages = error.message.split(',');
            processErrorMessage(errorsMessages);
        });
}

function setAggBy(selectedButton, cardId, orderId, aggByCode) {
    document.querySelector("[orderid='" + orderId + "']").setAttribute("data-card-aggby", aggByCode);

    const groupByButtonsElements = document.querySelectorAll('[agg-group-by]');

    groupByButtonsElements.forEach(element => {
        element.setAttribute("class", "badge bg-secondary border border-white");
    });

    selectedButton.setAttribute("class", "badge bg-primary border border-white");

    //refreshFecthCardHTML(cardId);

    //document.getElementById("groupByLoading_" + orderId).style.display = "block";

}

function refreshCard(cardId, orderId) {

    var cardDiv = document.querySelector("[orderid='" + orderId + "']");
    var filtersValue = "";
    dataFilterFieldsElements = cardDiv.querySelectorAll('[data-filter-field]');
    dataFilterFieldsElements.forEach(dataFilterFieldsElement => {
        var filterInputType = dataFilterFieldsElement.attributes["type"].value;
        var filterValue = "";
        if (filterInputType === "text") {
            filterValue = dataFilterFieldsElement.value;
        }
        else if (filterInputType === "date") {
            filterValue = dataFilterFieldsElement.attributes["date-value"].value;
        }
        else if (filterInputType === "dropdown") {
            filterValue = dataFilterFieldsElement.value;
            var filterCode = dataFilterFieldsElement.attributes["data-filter-field"].value;
            var dataListControl = document.getElementById("datalistOptions_" + filterCode + "_" + orderId);

            if (dataListControl != null) {
                var seletedOption = dataListControl.querySelector('[value="' + filterValue + '"]');

                if (seletedOption != null)
                    filterValue = seletedOption.attributes["id"].value;
            }

        }

        filtersValue += "{\"" + dataFilterFieldsElement.attributes["data-filter-field"].value + "\" : \"" + filterValue + "\"},";

    });

    filtersValue = "[" + filtersValue + "]";


    document.querySelector("[orderid='" + orderId + "']").setAttribute("data-card-filters", filtersValue);

    refreshFecthCardHTML(cardId);

    document.querySelector("[orderid='" + orderId + "']").innerHTML = "<div class='demo-inline-spacing text-center'> <div class='spinner-border spinner-border-sm text-primary' role='status'> <span class='visually-hidden'>Loading...</span> </div> </div>" + document.querySelector("[orderid='" + orderId + "']").innerHTML;
}

function setDateRange(control) {
    var filterCode = control.attributes["filterCode"].value;
    var orderId = control.attributes["orderId"].value;

    var fromValue = document.getElementById("date-input_from_" + filterCode + "_" + orderId).value;

    if (fromValue === "") {
        fromValue = "1000-12-31";
    }

    var toValue = document.getElementById("date-input_to_" + filterCode + "_" + orderId).value;

    if (toValue === "") {
        toValue = "2999-12-31";
    }

    document.getElementById("date-input-value_" + filterCode + "_" + orderId).setAttribute("date-value",
        "TRUNC(TO_DATE('" + fromValue + "', 'YYYY-MM-DD')) AND TRUNC(TO_DATE('" + toValue + "', 'YYYY-MM-DD'))");
}
function toggleDropdown(event) {
    const dropdown = document.querySelector('.dropdown-multi');
    dropdown.classList.toggle('open');

    // Stop the click from propagating to the document
    event.stopPropagation();
}

// Prevent click propagation inside dropdown content
function stopPropagation(event) {
    event.stopPropagation();
}

function setDropDownMulti() {
    // Function to toggle the dropdown

    // Close the dropdown when clicking outside
    document.addEventListener('click', function () {
        const dropdown = document.querySelector('.dropdown-multi');
        if (dropdown != null)
            dropdown.classList.remove('open');
    });

    // Example: Capture selected options
    document.querySelectorAll('.dropdown-content input[type="checkbox"]').forEach(checkbox => {
        checkbox.addEventListener('change', () => {
            const selected = Array.from(
                document.querySelectorAll('.dropdown-content input[type="checkbox"]:checked')
            ).map(input => input.value);

            console.log("Selected Options:", selected);
        });
    });
}

function getLoggedInUser() {

    var userProfile = getCookie("userprofile"); 

    return userProfile;
}

function showToast() {
    const toastPlacementExample = document.querySelector('.toast-placement-ex');
    toastPlacement = new bootstrap.Toast(toastPlacementExample);
    toastPlacement.show();


}

function clearToastMessages() {
    var errorMessageToast = document.getElementById("errorMessageToast");
    errorMessageToast.innerHTML = "";
}

function downloadTableExcelsheet(id, reportCode) {
    var tableHTML = document.getElementById(id).innerHTML;

    const cardBuilderRequest = {
        commonRequestMessage: tableHTML
    };

    var header = createHeader();

    fetch(webAPIURL + 'UIBuilder/DownloadTableExcelsheet', {
        method: 'POST',
        headers: header,
        body: JSON.stringify(prepareData(cardBuilderRequest))
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`Error: ${response.statusText}`);
            }
            return response.blob(); // Return the Blob promise
        })
        .then(blob => {
            // Create a download link and trigger download
            const downloadUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = downloadUrl;
            a.download = reportCode + ".xlsx"; // Default file name
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
        })
        .catch(error => console.error('Error:', error));
}

function getQueryParamCaseInsensitive(param) {
    const queryString = window.location.search; // Get the query string part of the URL
    const urlParams = new URLSearchParams(queryString);

    // Loop through all keys in the query string
    for (const [key, value] of urlParams.entries()) {
        if (key.toLowerCase() === param.toLowerCase()) {
            return value; // Return the matching value
        }
    }

    return null; // Return null if no matching parameter is found
}

function setCookie(name, value, days) {
    let date = new Date();
    date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000)); // Add 1 day in milliseconds
    let expires = "expires=" + date.toUTCString();
    document.cookie = name + "=" + value + "; " + expires + "; path=/";
}

function getCookie(name) {
    let cookies = document.cookie.split('; ');
    for (let i = 0; i < cookies.length; i++) {
        let cookie = cookies[i].split('=');
        if (cookie[0] === name) {
            return cookie[1];
        }
    }
    return null;
}

function expireCookie() {
    document.cookie = "userprofile=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/";
    window.location.href = "/Login.html";
}
