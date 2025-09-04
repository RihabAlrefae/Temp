[
    {
        "text": "[@Resources:InspectionVisitResources,COMPLETED_VISIT_REPORT_HEAD]", 
        "alignment": "center",
        "bold": true,
        "fontSize": 30,
        "color": "#007934"
    },
    {
        "text": "[@Resources:InspectionVisitResources,INSPECTION_VISIT_DETAILS]",
        "alignment": "right",
        "bold": true,
        "fontSize": 20,
        "color": "#203A72",
        "margin": [0, 0, 0, 7]
    },

    {
        "columns": [
            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,INSPECTION_SITE_TYPE]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    { "text": "@ArabicInspectionSiteTypeName", "fontSize": 13 },

                ],
                "width": "20%"
            },

            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,INSPECTION_SITE]", "bold": true, "fontSize": 14, "background": "#EEE"},
                    { "text": "@ArabicInspectionSiteName", "fontSize": 13 },
                ],
                "width": "30%"
            },

            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,INSPECTION_TYPE]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    { "text": "@ArabicInspectionTypeName", "fontSize": 13 },

                ],
                "width": "25%"

            },

            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,INSPECROT]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    { "text": "@ArabicInspectorName", "fontSize": 13 },

                ],
                "width": "25%",

            },
        ],
        "margin": [0, 0, 0, 7]

    },

    {
        "columns": [
            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,SCHEDULED_DATE]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    { "text": "@ScheduledDate", "fontSize": 12 },

                ]
            },
            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,INSPECTION_COMPLETED_DATE]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    { "text": "@CompletedDate", "fontSize": 12 },

                ]
            },
            {
                "stack": [
                    { "text": "[@Resources:InspectionVisitResources,TOTAL_ASSESMENT_VALUE]", "bold": true, "fontSize": 14, "background": "#EEE" },
                    {
                        "text": [
                            " % ",
                            { "text": "@FinalResultPercentage", "fontSize": 12 }
                            
                        ]
                    }
                    
                ]
            }
        ],
        "margin": [0, 0, 0, 7]
    },

    {
        "text": "[@Resources:InspectionVisitResources,DETAILED_RESULT]",
        "alignment": "right",
        "bold": true,
        "fontSize": 20,
        "color": "#203A72",
        "margin": [0, 0, 0, 2]
    },
    {
        "sourceName": "CategoryAssesments",
        "alignment": "right",
        "stack": [
            {
                "stack": [
                    {
                        "columns": [
                            {
                                "text": [" .", "@Record", ],
                                "bold": true, "fontSize": 14, "color": "#007934",
                                width: "3%"
                            },
                            {
                                "text":  "@NameArabic" ,
                                "bold": true, "fontSize": 18, "color": "#007934",
                                 width: "77%"
                            },
                            {
                                "text": [
                                    { text: " % ", "fontSize": 12, alignment: "left" },
                                    { text: "@CategoryAssessmentPercentage", "fontSize": 12, alignment: "left"  }
                                ],
                                "background": "#EEE",
                                width: "20%"

                            }
                        ],
                       
                        "width": "50%",
                    },
                    {
                        "layout": "lightHorizontalLines", // optional
                        "sourceName": "InspectionCategoryCriterias",
                        table: {
                            "headerRows": 1,
                            "widths": ["40%", "15%", "15%", "30%"],
                            body: [
                                [
                                    { "text": "[@Resources:InspectionVisitResources,CRITERIA_NAME]", "fillColor": "#EEE" },
                                    { "text": "[@Resources:InspectionVisitResources,CRITERIA_WEIGHT]", "fillColor": "#EEE" },
                                    { "text": "[@Resources:InspectionVisitResources,CRITERIA_ASSESSMENT_RESULT]", "fillColor": "#EEE" },
                                    { "text": "[@Resources:InspectionVisitResources,NOTES]", "fillColor": "#EEE" },
                                ],

                                [
                                    { "text": "@NameAr", "fontSize": 11 },
                                    { "text": "@CriteriaConfiguredWeight", "fontSize": 10, alignment: "center" },
                                    {
                                        "text": [
                                            { text: " % "},
                                            { "text": "@CriteriaAssessmentPercentage" }
                                        ],
                                        "fontSize": 10,
                                        alignment: "center" 
                                    },
                                    { "text": "@Note", "fontSize": 11, alignment: "center" }
                                ]
                            ]
                        }
                    },
                    // --- Line Separator ---
                    {
                        canvas: [
                            {
                                type: 'line',
                                x1: 0, y1: 5,
                                x2: 515, y2: 5, // A horizontal line from x=0 to x=515
                                lineWidth: 1,
                                lineColor: '#cccccc' // A light gray color
                            }
                        ],
                        margin: [0, 5, 0, 5] // Adds space above and below the line
                    },

                ]
            }

        ]
    }

]