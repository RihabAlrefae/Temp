// Project data structure for dynamic rendering
const projectsData = [
    {
        id: 1,
        name: "Allosaurus web app",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "On track",
        statusClass: "badge-success",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "Project description and additional details go here.",
            teamMembers: [
                { name: "T1", avatar: "https://ui-avatars.com/api/?name=T1&background=5D87FF&color=fff" },
                { name: "T2", avatar: "https://ui-avatars.com/api/?name=T2&background=5D87FF&color=fff" },
                { name: "T3", avatar: "https://ui-avatars.com/api/?name=T3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Design Phase", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 10500,
                spent: 6825,
                percentSpent: 65
            }
        }
    },
    {
        id: 2,
        name: "MicroRaptor website",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "A responsive website for showcasing MicroRaptor products and services.",
            teamMembers: [
                { name: "A1", avatar: "https://ui-avatars.com/api/?name=A1&background=5D87FF&color=fff" },
                { name: "A2", avatar: "https://ui-avatars.com/api/?name=A2&background=5D87FF&color=fff" },
                { name: "A3", avatar: "https://ui-avatars.com/api/?name=A3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Wireframing", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "UI Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" }
            ],
            budget: {
                total: 10500,
                spent: 5250,
                percentSpent: 50
            }
        }
    },
    {
        id: 3,
        name: "Tarius landing page",
        pm: {
            name: "JD",
            avatar: "https://ui-avatars.com/api/?name=JD&background=FF5733&color=fff"
        },
        status: "On hold",
        statusClass: "badge-default",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 0,
        timeline: {
            start: "-",
            end: "-"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "A landing page for the Tarius product launch, currently on hold pending client feedback.",
            teamMembers: [],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "On Hold", icon: "bi-pause-circle-fill", iconClass: "text-warning" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 10500,
                spent: 2100,
                percentSpent: 20
            }
        }
    },
    {
        id: 4,
        name: "Rugops App",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "At risk",
        statusClass: "badge-warning",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "Mobile application for Rugops platform, currently at risk due to technical challenges.",
            teamMembers: [
                { name: "D1", avatar: "https://ui-avatars.com/api/?name=D1&background=5D87FF&color=fff" },
                { name: "D2", avatar: "https://ui-avatars.com/api/?name=D2&background=5D87FF&color=fff" },
                { name: "D3", avatar: "https://ui-avatars.com/api/?name=D3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "At Risk", icon: "bi-exclamation-circle-fill", iconClass: "text-danger" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 10500,
                spent: 7350,
                percentSpent: 70
            }
        }
    },
    {
        id: 5,
        name: "Erketu",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "-",
        details: {
            description: "Internal tool for data analysis and reporting.",
            teamMembers: [
                { name: "E1", avatar: "https://ui-avatars.com/api/?name=E1&background=5D87FF&color=fff" },
                { name: "E2", avatar: "https://ui-avatars.com/api/?name=E2&background=5D87FF&color=fff" },
                { name: "E3", avatar: "https://ui-avatars.com/api/?name=E3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Research", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Deployment", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 0,
                spent: 0,
                percentSpent: 0
            }
        }
    },
    {
        id: 6,
        name: "Capricorn",
        pm: {
            name: "JD",
            avatar: "https://ui-avatars.com/api/?name=JD&background=FF5733&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "Client portal for Capricorn financial services.",
            teamMembers: [
                { name: "F1", avatar: "https://ui-avatars.com/api/?name=F1&background=5D87FF&color=fff" },
                { name: "F2", avatar: "https://ui-avatars.com/api/?name=F2&background=5D87FF&color=fff" },
                { name: "F3", avatar: "https://ui-avatars.com/api/?name=F3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "QA", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 10500,
                spent: 4200,
                percentSpent: 40
            }
        }
    },
    {
        id: 7,
        name: "Sagittarius",
        pm: {
            name: "JD",
            avatar: "https://ui-avatars.com/api/?name=JD&background=FF5733&color=fff"
        },
        status: "Potential risk",
        statusClass: "badge-error",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 0,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "-",
        details: {
            description: "Marketing campaign management system with potential resource constraints.",
            teamMembers: [
                { name: "G1", avatar: "https://ui-avatars.com/api/?name=G1&background=5D87FF&color=fff" },
                { name: "G2", avatar: "https://ui-avatars.com/api/?name=G2&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Research", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Planning", status: "At Risk", icon: "bi-exclamation-triangle-fill", iconClass: "text-warning" },
                { name: "Execution", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 8000,
                spent: 2000,
                percentSpent: 25
            }
        }
    },
    {
        id: 8,
        name: "Gemini",
        pm: {
            name: "RV",
            avatar: "https://ui-avatars.com/api/?name=RV&background=9C27B0&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "Dual-platform mobile application for event management.",
            teamMembers: [
                { name: "H1", avatar: "https://ui-avatars.com/api/?name=H1&background=5D87FF&color=fff" },
                { name: "H2", avatar: "https://ui-avatars.com/api/?name=H2&background=5D87FF&color=fff" },
                { name: "H3", avatar: "https://ui-avatars.com/api/?name=H3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "iOS Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Android Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" }
            ],
            budget: {
                total: 10500,
                spent: 5250,
                percentSpent: 50
            }
        }
    },
    {
        id: 9,
        name: "Pisces",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "15 Mar 2021, 12:47 PM",
        resources: 3,
        timeline: {
            start: "15 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 10.5k",
        details: {
            description: "Cloud-based data storage and synchronization solution.",
            teamMembers: [
                { name: "I1", avatar: "https://ui-avatars.com/api/?name=I1&background=5D87FF&color=fff" },
                { name: "I2", avatar: "https://ui-avatars.com/api/?name=I2&background=5D87FF&color=fff" },
                { name: "I3", avatar: "https://ui-avatars.com/api/?name=I3&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Architecture", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Backend Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Frontend Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" }
            ],
            budget: {
                total: 10500,
                spent: 6300,
                percentSpent: 60
            }
        }
    },
    // Additional projects for testing pagination and all status types
    {
        id: 10,
        name: "Aquila Dashboard",
        pm: {
            name: "PM",
            avatar: "https://ui-avatars.com/api/?name=PM&background=5D87FF&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "16 Mar 2021, 10:30 AM",
        resources: 4,
        timeline: {
            start: "20 May 2021",
            end: "25 Aug 2021"
        },
        estimation: "US$ 12.8k",
        details: {
            description: "Administrative dashboard for Aquila platform with analytics and reporting features.",
            teamMembers: [
                { name: "J1", avatar: "https://ui-avatars.com/api/?name=J1&background=5D87FF&color=fff" },
                { name: "J2", avatar: "https://ui-avatars.com/api/?name=J2&background=5D87FF&color=fff" },
                { name: "J3", avatar: "https://ui-avatars.com/api/?name=J3&background=5D87FF&color=fff" },
                { name: "J4", avatar: "https://ui-avatars.com/api/?name=J4&background=5D87FF&color=fff" }
            ],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" }
            ],
            budget: {
                total: 12800,
                spent: 5120,
                percentSpent: 40
            }
        }
    },
    {
        id: 11,
        name: "Velociraptor Mobile App",
        pm: {
            name: "KL",
            avatar: "https://ui-avatars.com/api/?name=KL&background=4CAF50&color=fff"
        },
        status: "At risk",
        statusClass: "badge-warning",
        lastUpdate: "16 Mar 2021, 11:15 AM",
        resources: 3,
        timeline: {
            start: "10 May 2021",
            end: "15 Aug 2021"
        },
        estimation: "US$ 15.0k",
        details: {
            description: "Mobile application for Velociraptor platform with real-time tracking features.",
            teamMembers: [
                { name: "K1", avatar: "https://ui-avatars.com/api/?name=K1&background=4CAF50&color=fff" },
                { name: "K2", avatar: "https://ui-avatars.com/api/?name=K2&background=4CAF50&color=fff" },
                { name: "K3", avatar: "https://ui-avatars.com/api/?name=K3&background=4CAF50&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "At Risk", icon: "bi-exclamation-circle-fill", iconClass: "text-danger" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 15000,
                spent: 9000,
                percentSpent: 60
            }
        }
    },
    {
        id: 12,
        name: "Triceratops CRM",
        pm: {
            name: "MN",
            avatar: "https://ui-avatars.com/api/?name=MN&background=FF9800&color=fff"
        },
        status: "On hold",
        statusClass: "badge-default",
        lastUpdate: "17 Mar 2021, 09:45 AM",
        resources: 0,
        timeline: {
            start: "-",
            end: "-"
        },
        estimation: "US$ 18.2k",
        details: {
            description: "Customer relationship management system for Triceratops Inc., currently on hold due to budget constraints.",
            teamMembers: [],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "On Hold", icon: "bi-pause-circle-fill", iconClass: "text-warning" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 18200,
                spent: 3640,
                percentSpent: 20
            }
        }
    },
    {
        id: 13,
        name: "Brachiosaurus Analytics",
        pm: {
            name: "OP",
            avatar: "https://ui-avatars.com/api/?name=OP&background=9C27B0&color=fff"
        },
        status: "Potential risk",
        statusClass: "badge-error",
        lastUpdate: "17 Mar 2021, 14:20 PM",
        resources: 2,
        timeline: {
            start: "05 Jun 2021",
            end: "10 Sep 2021"
        },
        estimation: "US$ 14.5k",
        details: {
            description: "Big data analytics platform with potential resource constraints.",
            teamMembers: [
                { name: "O1", avatar: "https://ui-avatars.com/api/?name=O1&background=9C27B0&color=fff" },
                { name: "O2", avatar: "https://ui-avatars.com/api/?name=O2&background=9C27B0&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Potential Risk", icon: "bi-exclamation-triangle-fill", iconClass: "text-warning" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 14500,
                spent: 4350,
                percentSpent: 30
            }
        }
    },
    {
        id: 14,
        name: "Stegosaurus E-commerce",
        pm: {
            name: "QR",
            avatar: "https://ui-avatars.com/api/?name=QR&background=FF5733&color=fff"
        },
        status: "Archived",
        statusClass: "badge-default",
        lastUpdate: "10 Mar 2021, 16:30 PM",
        resources: 0,
        timeline: {
            start: "01 Jan 2021",
            end: "15 Mar 2021"
        },
        estimation: "US$ 9.8k",
        details: {
            description: "E-commerce platform for Stegosaurus brand, successfully completed and archived.",
            teamMembers: [
                { name: "Q1", avatar: "https://ui-avatars.com/api/?name=Q1&background=FF5733&color=fff" },
                { name: "Q2", avatar: "https://ui-avatars.com/api/?name=Q2&background=FF5733&color=fff" },
                { name: "Q3", avatar: "https://ui-avatars.com/api/?name=Q3&background=FF5733&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Testing", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" }
            ],
            budget: {
                total: 9800,
                spent: 9800,
                percentSpent: 100
            }
        }
    },
    {
        id: 15,
        name: "Diplodocus HR System",
        pm: {
            name: "ST",
            avatar: "https://ui-avatars.com/api/?name=ST&background=2196F3&color=fff"
        },
        status: "Archived",
        statusClass: "badge-default",
        lastUpdate: "05 Mar 2021, 11:45 AM",
        resources: 0,
        timeline: {
            start: "15 Dec 2020",
            end: "28 Feb 2021"
        },
        estimation: "US$ 11.2k",
        details: {
            description: "Human resources management system, completed and archived.",
            teamMembers: [
                { name: "S1", avatar: "https://ui-avatars.com/api/?name=S1&background=2196F3&color=fff" },
                { name: "S2", avatar: "https://ui-avatars.com/api/?name=S2&background=2196F3&color=fff" }
            ],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Deployment", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" }
            ],
            budget: {
                total: 11200,
                spent: 10640,
                percentSpent: 95
            }
        }
    },
    {
        id: 16,
        name: "Ankylosaurus Security",
        pm: {
            name: "UV",
            avatar: "https://ui-avatars.com/api/?name=UV&background=673AB7&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "18 Mar 2021, 09:15 AM",
        resources: 5,
        timeline: {
            start: "01 Jun 2021",
            end: "15 Sep 2021"
        },
        estimation: "US$ 20.0k",
        details: {
            description: "Enterprise security solution with advanced threat detection.",
            teamMembers: [
                { name: "U1", avatar: "https://ui-avatars.com/api/?name=U1&background=673AB7&color=fff" },
                { name: "U2", avatar: "https://ui-avatars.com/api/?name=U2&background=673AB7&color=fff" },
                { name: "U3", avatar: "https://ui-avatars.com/api/?name=U3&background=673AB7&color=fff" },
                { name: "U4", avatar: "https://ui-avatars.com/api/?name=U4&background=673AB7&color=fff" },
                { name: "U5", avatar: "https://ui-avatars.com/api/?name=U5&background=673AB7&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Architecture", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 20000,
                spent: 5000,
                percentSpent: 25
            }
        }
    },
    {
        id: 17,
        name: "Parasaurolophus CMS",
        pm: {
            name: "WX",
            avatar: "https://ui-avatars.com/api/?name=WX&background=E91E63&color=fff"
        },
        status: "Potential risk",
        statusClass: "badge-error",
        lastUpdate: "18 Mar 2021, 13:40 PM",
        resources: 3,
        timeline: {
            start: "10 Jun 2021",
            end: "20 Sep 2021"
        },
        estimation: "US$ 13.7k",
        details: {
            description: "Content management system with potential timeline risks.",
            teamMembers: [
                { name: "W1", avatar: "https://ui-avatars.com/api/?name=W1&background=E91E63&color=fff" },
                { name: "W2", avatar: "https://ui-avatars.com/api/?name=W2&background=E91E63&color=fff" },
                { name: "W3", avatar: "https://ui-avatars.com/api/?name=W3&background=E91E63&color=fff" }
            ],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Development", status: "Potential Risk", icon: "bi-exclamation-triangle-fill", iconClass: "text-warning" }
            ],
            budget: {
                total: 13700,
                spent: 4110,
                percentSpent: 30
            }
        }
    },
    {
        id: 18,
        name: "Spinosaurus Analytics",
        pm: {
            name: "YZ",
            avatar: "https://ui-avatars.com/api/?name=YZ&background=009688&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "19 Mar 2021, 10:20 AM",
        resources: 4,
        timeline: {
            start: "15 Jun 2021",
            end: "30 Sep 2021"
        },
        estimation: "US$ 16.5k",
        details: {
            description: "Data analytics platform with visualization tools.",
            teamMembers: [
                { name: "Y1", avatar: "https://ui-avatars.com/api/?name=Y1&background=009688&color=fff" },
                { name: "Y2", avatar: "https://ui-avatars.com/api/?name=Y2&background=009688&color=fff" },
                { name: "Y3", avatar: "https://ui-avatars.com/api/?name=Y3&background=009688&color=fff" },
                { name: "Y4", avatar: "https://ui-avatars.com/api/?name=Y4&background=009688&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Data Modeling", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Frontend Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 16500,
                spent: 4950,
                percentSpent: 30
            }
        }
    },
    {
        id: 19,
        name: "Tyrannosaurus Portal",
        pm: {
            name: "AB",
            avatar: "https://ui-avatars.com/api/?name=AB&background=795548&color=fff"
        },
        status: "At risk",
        statusClass: "badge-warning",
        lastUpdate: "19 Mar 2021, 15:10 PM",
        resources: 2,
        timeline: {
            start: "01 Jul 2021",
            end: "15 Oct 2021"
        },
        estimation: "US$ 22.0k",
        details: {
            description: "Enterprise portal with integration challenges causing risk.",
            teamMembers: [
                { name: "A1", avatar: "https://ui-avatars.com/api/?name=A1&background=795548&color=fff" },
                { name: "A2", avatar: "https://ui-avatars.com/api/?name=A2&background=795548&color=fff" }
            ],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Architecture", status: "At Risk", icon: "bi-exclamation-circle-fill", iconClass: "text-danger" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 22000,
                spent: 6600,
                percentSpent: 30
            }
        }
    },
    {
        id: 20,
        name: "Brontosaurus ERP",
        pm: {
            name: "CD",
            avatar: "https://ui-avatars.com/api/?name=CD&background=3F51B5&color=fff"
        },
        status: "On hold",
        statusClass: "badge-default",
        lastUpdate: "20 Mar 2021, 09:30 AM",
        resources: 0,
        timeline: {
            start: "-",
            end: "-"
        },
        estimation: "US$ 25.0k",
        details: {
            description: "Enterprise resource planning system on hold due to stakeholder review.",
            teamMembers: [],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "On Hold", icon: "bi-pause-circle-fill", iconClass: "text-warning" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 25000,
                spent: 5000,
                percentSpent: 20
            }
        }
    },
    {
        id: 21,
        name: "Pterodactyl Messaging",
        pm: {
            name: "EF",
            avatar: "https://ui-avatars.com/api/?name=EF&background=FF5722&color=fff"
        },
        status: "Archived",
        statusClass: "badge-default",
        lastUpdate: "01 Mar 2021, 14:15 PM",
        resources: 0,
        timeline: {
            start: "01 Nov 2020",
            end: "28 Feb 2021"
        },
        estimation: "US$ 8.5k",
        details: {
            description: "Real-time messaging platform, completed and archived.",
            teamMembers: [
                { name: "E1", avatar: "https://ui-avatars.com/api/?name=E1&background=FF5722&color=fff" },
                { name: "E2", avatar: "https://ui-avatars.com/api/?name=E2&background=FF5722&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Testing", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" }
            ],
            budget: {
                total: 8500,
                spent: 8500,
                percentSpent: 100
            }
        }
    },
    {
        id: 22,
        name: "Iguanodon Mobile App",
        pm: {
            name: "GH",
            avatar: "https://ui-avatars.com/api/?name=GH&background=8BC34A&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "21 Mar 2021, 11:25 AM",
        resources: 3,
        timeline: {
            start: "15 Jul 2021",
            end: "30 Oct 2021"
        },
        estimation: "US$ 14.0k",
        details: {
            description: "Cross-platform mobile application for field service management.",
            teamMembers: [
                { name: "G1", avatar: "https://ui-avatars.com/api/?name=G1&background=8BC34A&color=fff" },
                { name: "G2", avatar: "https://ui-avatars.com/api/?name=G2&background=8BC34A&color=fff" },
                { name: "G3", avatar: "https://ui-avatars.com/api/?name=G3&background=8BC34A&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 14000,
                spent: 5600,
                percentSpent: 40
            }
        }
    },
    {
        id: 23,
        name: "Pachycephalosaurus CRM",
        pm: {
            name: "IJ",
            avatar: "https://ui-avatars.com/api/?name=IJ&background=607D8B&color=fff"
        },
        status: "Potential risk",
        statusClass: "badge-error",
        lastUpdate: "21 Mar 2021, 16:40 PM",
        resources: 2,
        timeline: {
            start: "01 Aug 2021",
            end: "15 Nov 2021"
        },
        estimation: "US$ 17.8k",
        details: {
            description: "Customer relationship management system with potential resource constraints.",
            teamMembers: [
                { name: "I1", avatar: "https://ui-avatars.com/api/?name=I1&background=607D8B&color=fff" },
                { name: "I2", avatar: "https://ui-avatars.com/api/?name=I2&background=607D8B&color=fff" }
            ],
            milestones: [
                { name: "Requirements", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Design", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Development", status: "Potential Risk", icon: "bi-exclamation-triangle-fill", iconClass: "text-warning" }
            ],
            budget: {
                total: 17800,
                spent: 5340,
                percentSpent: 30
            }
        }
    },
    {
        id: 24,
        name: "Dilophosaurus Analytics",
        pm: {
            name: "KL",
            avatar: "https://ui-avatars.com/api/?name=KL&background=9E9E9E&color=fff"
        },
        status: "Archived",
        statusClass: "badge-default",
        lastUpdate: "25 Feb 2021, 10:50 AM",
        resources: 0,
        timeline: {
            start: "15 Oct 2020",
            end: "20 Feb 2021"
        },
        estimation: "US$ 12.3k",
        details: {
            description: "Business intelligence platform, completed and archived.",
            teamMembers: [
                { name: "K1", avatar: "https://ui-avatars.com/api/?name=K1&background=9E9E9E&color=fff" },
                { name: "K2", avatar: "https://ui-avatars.com/api/?name=K2&background=9E9E9E&color=fff" },
                { name: "K3", avatar: "https://ui-avatars.com/api/?name=K3&background=9E9E9E&color=fff" }
            ],
            milestones: [
                { name: "Planning", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Deployment", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" }
            ],
            budget: {
                total: 12300,
                spent: 11685,
                percentSpent: 95
            }
        }
    },
    {
        id: 25,
        name: "Compsognathus Mobile App",
        pm: {
            name: "MN",
            avatar: "https://ui-avatars.com/api/?name=MN&background=00BCD4&color=fff"
        },
        status: "On track",
        statusClass: "badge-info",
        lastUpdate: "22 Mar 2021, 09:15 AM",
        resources: 2,
        timeline: {
            start: "15 Aug 2021",
            end: "30 Nov 2021"
        },
        estimation: "US$ 9.5k",
        details: {
            description: "Lightweight mobile application for task management.",
            teamMembers: [
                { name: "M1", avatar: "https://ui-avatars.com/api/?name=M1&background=00BCD4&color=fff" },
                { name: "M2", avatar: "https://ui-avatars.com/api/?name=M2&background=00BCD4&color=fff" }
            ],
            milestones: [
                { name: "Design", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "In Progress", icon: "bi-arrow-right-circle-fill", iconClass: "text-primary" },
                { name: "Testing", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 9500,
                spent: 3800,
                percentSpent: 40
            }
        }
    },
    {
        id: 26,
        name: "Gallimimus Web Portal",
        pm: {
            name: "OP",
            avatar: "https://ui-avatars.com/api/?name=OP&background=CDDC39&color=fff"
        },
        status: "On hold",
        statusClass: "badge-default",
        lastUpdate: "22 Mar 2021, 14:30 PM",
        resources: 0,
        timeline: {
            start: "-",
            end: "-"
        },
        estimation: "US$ 13.2k",
        details: {
            description: "Web portal for client services, on hold pending requirements clarification.",
            teamMembers: [],
            milestones: [
                { name: "Requirements", status: "On Hold", icon: "bi-pause-circle-fill", iconClass: "text-warning" },
                { name: "Design", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" },
                { name: "Development", status: "Pending", icon: "bi-circle", iconClass: "text-secondary" }
            ],
            budget: {
                total: 13200,
                spent: 1320,
                percentSpent: 10
            }
        }
    },
    {
        id: 27,
        name: "Archaeopteryx Platform",
        pm: {
            name: "QR",
            avatar: "https://ui-avatars.com/api/?name=QR&background=FFC107&color=fff"
        },
        status: "Archived",
        statusClass: "badge-default",
        lastUpdate: "15 Feb 2021, 11:20 AM",
        resources: 0,
        timeline: {
            start: "01 Sep 2020",
            end: "10 Feb 2021"
        },
        estimation: "US$ 16.8k",
        details: {
            description: "Cloud platform for distributed computing, completed and archived.",
            teamMembers: [
                { name: "Q1", avatar: "https://ui-avatars.com/api/?name=Q1&background=FFC107&color=fff" },
                { name: "Q2", avatar: "https://ui-avatars.com/api/?name=Q2&background=FFC107&color=fff" },
                { name: "Q3", avatar: "https://ui-avatars.com/api/?name=Q3&background=FFC107&color=fff" },
                { name: "Q4", avatar: "https://ui-avatars.com/api/?name=Q4&background=FFC107&color=fff" }
            ],
            milestones: [
                { name: "Architecture", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Development", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" },
                { name: "Testing", status: "Completed", icon: "bi-check-circle-fill", iconClass: "text-success" }
            ],
            budget: {
                total: 16800,
                spent: 16800,
                percentSpent: 100
            }
        }
    }
];

// Status counts for tab navigation
const statusCounts = {
    "All": 27,
    "Risk": 3,
    "On hold": 3,
    "Potential risk": 3,
    "On track": 9,
    "Archived": 5
};

// Application state
let appState = {
    currentView: 'table', // 'table' or 'card'
    currentPage: 1,
    itemsPerPage: 20,
    totalItems: projectsData.length,
    currentFilter: 'All',
    searchTerm: '',
    sortColumn: '',
    sortDirection: 'none'
};
