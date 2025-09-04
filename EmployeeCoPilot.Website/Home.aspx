<%@ Page Title="" Language="C#" MasterPageFile="~/Masters/EmployeeCoPilotMaster.master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="EmployeeCoPilot.Website.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-md-6 col-12">
            <div class="row">
                <div class="col-md-6 col-12">
                    <div class="card card-border-shadow-primary mb-4">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div class="w-100">
                                    <div class="d-flex align-items-center mb-2 justify-content-between">
                                        <div class="d-flex">
                                            <div class="avatar me-4">
                                                <span class="avatar-initial rounded bg-label-info"><i class="icon-base bx bx-task icon-lg"></i></span>
                                            </div>
                                            <h4 class="mb-0">120</h4>
                                        </div>
                                        <div>
                                            <button type="button" class="btn rounded-pill btn-icon btn-outline-info">
                                                <span class="icon-base bx bx-up-arrow-alt icon-md"></span>
                                            </button>
                                        </div>
                                    </div>
                                    <p class="mb-2 fw-bold">بإنتظار الإستلام</p>
                                    <div class="d-flex align-items-center">
                                        <div class="progress w-100 me-2" style="height: 8px;">
                                            <div class="progress-bar bg-info shadow-none" style="width: 78%" role="progressbar" aria-valuenow="78" aria-valuemin="0" aria-valuemax="100"></div>
                                        </div>
                                        <small>78%</small>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-12">
                    <div class="card card-border-shadow-warning mb-4">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div class="w-100">
                                    <div class="d-flex align-items-center mb-2 justify-content-between">
                                        <div class="d-flex">
                                            <div class="avatar me-4">
                                                <span class="avatar-initial rounded bg-label-info"><i class="icon-base bx bx-task icon-lg"></i></span>
                                            </div>
                                            <h4 class="mb-0">120</h4>
                                        </div>
                                        <div>
                                            <button type="button" class="btn rounded-pill btn-icon btn-outline-info">
                                                <span class="icon-base bx bx-up-arrow-alt icon-md"></span>
                                            </button>
                                        </div>
                                    </div>
                                    <p class="mb-2 fw-bold">بإنتظار الإستلام</p>
                                    <div class="d-flex align-items-center">
                                        <div class="progress w-100 me-2" style="height: 8px;">
                                            <div class="progress-bar bg-info shadow-none" style="width: 78%" role="progressbar" aria-valuenow="78" aria-valuemin="0" aria-valuemax="100"></div>
                                        </div>
                                        <small>78%</small>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-12">

                    <div class="card card-border-shadow-info mb-4">
                        <div class="card-body">

                            <div class="d-flex justify-content-between">
                                <div class="w-100">
                                    <div class="d-flex align-items-center mb-2 justify-content-between">
                                        <div class="d-flex">
                                            <div class="avatar me-4">
                                                <span class="avatar-initial rounded bg-label-info"><i class="icon-base bx bx-task icon-lg"></i></span>
                                            </div>
                                            <h4 class="mb-0">120</h4>
                                        </div>
                                        <div>
                                            <button type="button" class="btn rounded-pill btn-icon btn-outline-info">
                                                <span class="icon-base bx bx-up-arrow-alt icon-md"></span>
                                            </button>

                                        </div>
                                    </div>
                                    <p class="mb-2 fw-bold">بإنتظار الإستلام</p>
                                </div>
                            </div>

                        </div>
                    </div>


                </div>

                <div class="col-md-6 col-12">

                    <div class="card card-border-shadow-success mb-4">
                        <div class="card-body">
                            <div class="d-flex justify-content-between">
                                <div class="w-100">
                                    <div class="d-flex align-items-center mb-2 justify-content-between">
                                        <div class="d-flex">
                                            <div class="avatar me-4">
                                                <span class="avatar-initial rounded bg-label-info"><i class="icon-base bx bx-task icon-lg"></i></span>
                                            </div>
                                            <h4 class="mb-0">120</h4>
                                        </div>
                                        <div>
                                            <button type="button" class="btn rounded-pill btn-icon btn-outline-info">
                                                <span class="icon-base bx bx-up-arrow-alt icon-md"></span>
                                            </button>
                                        </div>
                                    </div>
                                    <p class="mb-2 fw-bold">بإنتظار الإستلام</p>
                                </div>
                            </div>

                        </div>
                    </div>

                </div>
            </div>

        </div>
        <div class="col-md-6 col-12">
            <div class="row">
                <div class="col-md-6 col-12">
                    <div class="card mb-4">
                        <div class="card-header d-flex justify-content-between">
                            <div class="card-title mb-0">
                                <h5 class="m-0 me-2">المهام المتأخرة</h5>
                            </div>
                            <div>
                                <button type="button" class="btn btn-sm btn-danger">عرض الكل</button>
                            </div>
                        </div>
                        <div class="card-body">
                            <ul class="timeline mb-0">
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-danger border-0 shadow-none">
                                        <i class="icon-base bx bx-task-x"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-danger text-uppercase">12-12-2024</small>
                                        </div>
                                        <h6 class="my-50">تسليم نطاق عمل مشروع</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-danger border-0 shadow-none">
                                        <i class="icon-base bx bx-task-x"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-danger text-uppercase">15-12-2024</small>
                                        </div>
                                        <h6 class="my-50">تسليم تقرير المؤشرات</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-danger border-0 shadow-none">
                                        <i class="icon-base bx bx-task-x"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-danger text-uppercase">15-12-2024</small>
                                        </div>
                                        <h6 class="my-50">تسليم تقرير المؤشرات</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>

                            </ul>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-12">
                    <div class="card mb-4">
                        <div class="card-header d-flex justify-content-between">
                            <div class="card-title mb-0">
                                <h5 class="m-0 me-2">المهام القادمة</h5>
                            </div>
                            <div>
                                <button type="button" class="btn btn-sm btn-primary">عرض الكل</button>
                            </div>
                        </div>
                        <div class="card-body">
                            <ul class="timeline mb-0">
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-primary border-0 shadow-none">
                                        <i class="icon-base bx bx-task"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-primary text-uppercase">20-01-2025</small>
                                        </div>
                                        <h6 class="my-50">تسليم نطاق عمل مشروع</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-primary border-0 shadow-none">
                                        <i class="icon-base bx bx-task"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-primary text-uppercase">28-01-2025</small>
                                        </div>
                                        <h6 class="my-50">تسليم تقرير المؤشرات</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>
                                <li class="timeline-item ps-6 border-left-dashed">
                                    <span class="timeline-indicator-advanced timeline-indicator-primary border-0 shadow-none">
                                        <i class="icon-base bx bx-task"></i>
                                    </span>
                                    <div class="timeline-event ps-1">
                                        <div class="timeline-header">
                                            <small class="text-primary text-uppercase">02-02-2025</small>
                                        </div>
                                        <h6 class="my-50">تسليم تقرير المؤشرات</h6>
                                        <%--<p class="text-body mb-0">101 Boulder, California(CA), 95959</p>--%>
                                    </div>
                                </li>

                            </ul>
                        </div>
                    </div>
                </div>

            </div>

        </div>
    </div>

    <div class="flex-grow-0 container-p-y container-fluid">
        <div class="col-12">
            <div class="card">
                <div class="card-header">
                    <div class="d-flex">
                        <div class="p-2 mt-2 d-flex" style="border-right: red 4px solid;">
                            <span class="fw-bolder">المهام المتأخرة</span>
                            <span class="badge bg-danger rounded-pill m-2 mt-0 mb-0">3</span>
                        </div>
                        <div class="mt-2 w-75">
                            <input id="roundedInput" class="form-control rounded-pill border-danger " type="text" placeholder="ابحث عن...">
                        </div>
                    </div>
                </div>
                <div class="card-body">
                    <div class="card-datatable table-responsive">
                        <div id="DataTables_Table_0_wrapper" class="dt-container dt-bootstrap5 dt-empty-footer">

                            <div class="justify-content-between dt-layout-table">
                                <div class="d-md-flex justify-content-between align-items-center dt-layout-full table-responsive">
                                    <table class="datatables-review table border-top dataTable dtr-column" id="DataTables_Table_0" aria-describedby="DataTables_Table_0_info" style="width: 100%;">
                                        <colgroup>
                                            <col data-dt-column="1" style="width: 58px;">
                                            <col data-dt-column="2" style="width: 322.312px;">
                                            <col data-dt-column="3" style="width: 256.438px;">
                                            <col data-dt-column="4" style="width: 638.219px;">
                                            <col data-dt-column="5" style="width: 130.625px;">
                                            <col data-dt-column="6" style="width: 120.422px;">
                                            <col data-dt-column="7" style="width: 94.9844px;">
                                        </colgroup>
                                        <thead>
                                            <tr>
                                                <th data-dt-column="0" class="control dt-orderable-none dtr-hidden" rowspan="1" colspan="1" aria-label="" style="display: none;"><span class="dt-column-title"></span><span class="dt-column-order"></span></th>
                                                <th data-dt-column="1" rowspan="1" colspan="1" class="dt-select dt-orderable-none" aria-label="" style=""><span class="dt-column-title"></span><span class="dt-column-order"></span>
                                                    <input class="form-check-input" type="checkbox" aria-label="Select all rows"></th>
                                                <th data-dt-column="2" rowspan="1" colspan="1" class="dt-orderable-asc dt-orderable-desc dt-ordering-asc" aria-sort="ascending" aria-label="Product: Activate to invert sorting" tabindex="0" style=""><span class="dt-column-title" role="button">Product</span><span class="dt-column-order"></span></th>
                                                <th class="text-nowrap dt-orderable-asc dt-orderable-desc" data-dt-column="3" rowspan="1" colspan="1" aria-label="Reviewer: Activate to sort" tabindex="0" style=""><span class="dt-column-title" role="button">Reviewer</span><span class="dt-column-order"></span></th>
                                                <th data-dt-column="4" rowspan="1" colspan="1" class="dt-orderable-none" aria-label="Review" style=""><span class="dt-column-title">Review</span><span class="dt-column-order"></span></th>
                                                <th data-dt-column="5" rowspan="1" colspan="1" class="dt-orderable-asc dt-orderable-desc" aria-label="Date: Activate to sort" tabindex="0" style=""><span class="dt-column-title" role="button">Date</span><span class="dt-column-order"></span></th>
                                                <th class="text-nowrap dt-orderable-asc dt-orderable-desc" data-dt-column="6" rowspan="1" colspan="1" aria-label="Status: Activate to sort" tabindex="0" style=""><span class="dt-column-title" role="button">Status</span><span class="dt-column-order"></span></th>
                                                <th data-dt-column="7" rowspan="1" colspan="1" class="dt-orderable-none" aria-label="Actions" style=""><span class="dt-column-title">Actions</span><span class="dt-column-order"></span></th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-9.png" alt="Product-9" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Air Jordan</span>
                                                            <small>Air Jordan is a line of basketball shoes produced by Nike</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/5.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Gisela Leppard</span></a>
                                                            <small class="text-nowrap">gleppard8@yandex.ru</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="poor" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor"><input name="score" type="hidden" value="2" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Ut mauris</p>
                                                        <small class="text-break">Fusce consequat. Nulla nisl. Nunc nisl.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Apr 20, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown" aria-expanded="false">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end" style="">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-13.png" alt="Product-13" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Amazon Fire TV</span>
                                                            <small>4K UHD smart TV, stream live TV without cable</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4"><span class="avatar-initial rounded-circle bg-label-primary">TV</span></div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Tracey Ventham</span></a>
                                                            <small class="text-nowrap">tventhamc@thetimes.co.uk</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="regular" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular"><input name="score" type="hidden" value="3" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">At nunc commodo placerat praesent</p>
                                                        <small class="text-break">Aenean fermentum. Donec ut mauris eget massa tempor convallis. Nulla neque libero, convallis eget, eleifend luctus, ultricies eu, nibh.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Mar 17, 2021</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-15.png" alt="Product-15" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Apple iPad</span>
                                                            <small>10.2-inch Retina Display, 64GB</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/10.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Jabez Heggs</span></a>
                                                            <small class="text-nowrap">jheggse@nba.com</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="bad" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad"><input name="score" type="hidden" value="1" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Ac consequat</p>
                                                        <small class="text-break">Curabitur at ipsum ac tellus semper interdum. Mauris ullamcorper purus sit amet nulla. Quisque arcu libero, rutrum ac, lobortis vel, dapibus at, diam.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Apr 21, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-5.png" alt="Product-5" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Apple Watch Series 7</span>
                                                            <small>Starlight Aluminum Case with Starlight Sport Band.</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/9.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Ethel Zanardii</span></a>
                                                            <small class="text-nowrap">ezanardii4@mapy.cz</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="bad" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad"><input name="score" type="hidden" value="1" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Etiam faucibus cursus</p>
                                                        <small class="text-break">Cras non velit nec nisi vulputate nonummy. Maecenas tincidunt lacus at velit. Vivamus vel nulla eget eros elementum pellentesque.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Jun 12, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-warning" text-capitalize="">Pending</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-16.png" alt="Product-16" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">BANGE Anti Theft Backpack</span>
                                                            <small>Smart Business Laptop Fits 15.6 Inch Notebook</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/3.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Micaela Rowesby</span></a>
                                                            <small class="text-nowrap">mrowesbyf@surveymonkey.com</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="bad" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad"><input name="score" type="hidden" value="1" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Mattis egestas metus</p>
                                                        <small class="text-break">Morbi porttitor lorem id ligula. Suspendisse ornare consequat lectus. In est risus, auctor sed, tristique in, tempus sit amet, sem.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Dec 11, 2021</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-18.png" alt="Product-18" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Canon EOS Rebel T7</span>
                                                            <small>18-55mm Lens | Built-in Wi-Fi | 24.1 MP CMOS Sensor</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4"><span class="avatar-initial rounded-circle bg-label-primary">EB</span></div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Emery Breitling</span></a>
                                                            <small class="text-nowrap">ebreitlingh@friendfeed.com</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="gorgeous" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous"><input name="score" type="hidden" value="5" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Nec nisi vulputate</p>
                                                        <small class="text-break">Proin interdum mauris non ligula pellentesque ultrices. Phasellus id sapien in sapien iaculis congue. Vivamus metus arcu, adipiscing molestie, hendrerit at, vulputate vitae, nisl.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Dec 1, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-warning" text-capitalize="">Pending</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-3.png" alt="Product-3" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Dohioue Wall Clock</span>
                                                            <small>Modern 10 Inch Battery Operated Wall Clocks</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/9.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Francyne Coulthurst</span></a>
                                                            <small class="text-nowrap">fcoulthurst2@upenn.edu</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="poor" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="poor"><input name="score" type="hidden" value="2" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Neque libero convallis</p>
                                                        <small class="text-break">Phasellus in felis. Donec semper sapien a libero. Nam dui.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Aug 10, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-2.png" alt="Product-2" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Echo Dot (4th Gen)</span>
                                                            <small>Echo Dot Smart speaker with Alexa</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/13.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Stacey Hallgalley</span></a>
                                                            <small class="text-nowrap">shallgalley1@google.nl</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="gorgeous" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="gorgeous"><input name="score" type="hidden" value="5" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Libero ut</p>
                                                        <small class="text-break">Aliquam quis turpis eget elit sodales scelerisque. Mauris sit amet eros. Suspendisse accumsan tortor quis turpis.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Mar 21, 2021</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-19.png" alt="Product-19" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">Honiway Wall Mirror</span>
                                                            <small>Decorative 12 inch Rustic Wood Mirror Sunburst Boho</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4">
                                                                <img src="../../assets/img/avatars/12.png" alt="Avatar" class="rounded-circle">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Wilona Fields</span></a>
                                                            <small class="text-nowrap">wfieldsi@columbia.edu</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="bad" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="bad"><input name="score" type="hidden" value="1" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Parturient montes nascetur ridiculus</p>
                                                        <small class="text-break">Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Proin risus. Praesent lectus.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Mar 30, 2020</span></td>
                                                <td class="" style=""><span class="badge bg-label-success" text-capitalize="">Published</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="control dtr-hidden" tabindex="0" style="display: none;"></td>
                                                <td class="dt-select" style="">
                                                    <input aria-label="Select row" class="form-check-input" type="checkbox"></td>
                                                <td class="sorting_1" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar me-4 rounded-2 bg-label-secondary">
                                                                <img src="../../assets/img/ecommerce-images/product-4.png" alt="Product-4" class="rounded">
                                                            </div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <span class="fw-medium text-nowrap text-heading">INZCOU Running Shoes</span>
                                                            <small>Lightweight Tennis Shoes Non Slip Gym Workout Shoes</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div class="d-flex justify-content-start align-items-center customer-name">
                                                        <div class="avatar-wrapper">
                                                            <div class="avatar avatar-sm me-4"><span class="avatar-initial rounded-circle bg-label-danger">ND</span></div>
                                                        </div>
                                                        <div class="d-flex flex-column">
                                                            <a href="app-ecommerce-customer-details-overview.html"><span class="fw-medium">Nate De Mitris</span></a>
                                                            <small class="text-nowrap">nde3@intel.com</small>
                                                        </div>
                                                    </div>
                                                </td>
                                                <td class="" style="">
                                                    <div>
                                                        <div class="read-only-ratings raty mb-1" data-number="5" title="regular" data-read-only="true" style="pointer-events: none;">
                                                            <img alt="1" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="2" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="3" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='%23FFD700' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="4" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular">&nbsp;<img alt="5" src="data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='16' %3E%3Cpath fill='rgb(228,230,232)' d='M21.947 9.179a1 1 0 0 0-.868-.676l-5.701-.453l-2.467-5.461a.998.998 0 0 0-1.822-.001L8.622 8.05l-5.701.453a1 1 0 0 0-.619 1.713l4.213 4.107l-1.49 6.452a1 1 0 0 0 1.53 1.057L12 18.202l5.445 3.63a1.001 1.001 0 0 0 1.517-1.106l-1.829-6.4l4.536-4.082c.297-.268.406-.686.278-1.065'/%3E%3C/svg%3E" title="regular"><input name="score" type="hidden" value="3" readonly="">
                                                        </div>
                                                        <p class="h6 mb-1 text-truncate">Accumsan tellus nisi eu</p>
                                                        <small class="text-break">Praesent id massa id nisl venenatis lacinia. Aenean sit amet justo. Morbi ut odio.</small>
                                                    </div>
                                                </td>
                                                <td class="" style=""><span class="text-nowrap">Dec 18, 2021</span></td>
                                                <td class="" style=""><span class="badge bg-label-warning" text-capitalize="">Pending</span></td>
                                                <td class="" style="">
                                                    <div class="text-xxl-center">
                                                        <div class="dropdown">
                                                            <a href="javascript:void(0);" class="btn btn-icon dropdown-toggle hide-arrow p-0" data-bs-toggle="dropdown">
                                                                <i class="icon-base bx bx-dots-vertical-rounded icon-md"></i>
                                                            </a>
                                                            <div class="dropdown-menu dropdown-menu-end">
                                                                <a href="javascript:void(0);" class="dropdown-item">Download</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Edit</a>
                                                                <a href="javascript:void(0);" class="dropdown-item">Duplicate</a>
                                                                <div class="dropdown-divider"></div>
                                                                <a href="javascript:void(0);" class="dropdown-item delete-record text-danger">Delete</a>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </td>
                                            </tr>
                                        </tbody>
                                        <tfoot></tfoot>
                                    </table>
                                </div>
                            </div>
                            <div class="row mx-3 justify-content-between">
                                <div class="d-md-flex justify-content-between align-items-center dt-layout-start col-md-auto me-auto px-3">
                                    <div class="dt-info" aria-live="polite" id="DataTables_Table_0_info" role="status">Showing 1 to 10 of 100 entries</div>
                                </div>
                                <div class="d-md-flex justify-content-between align-items-center dt-layout-end col-md-auto ms-auto px-3 d-flex gap-md-0 gap-4">
                                    <div class="dt-paging">
                                        <nav aria-label="pagination">
                                            <ul class="pagination">
                                                <li class="dt-paging-button page-item disabled">
                                                    <button class="page-link previous" role="link" type="button" aria-controls="DataTables_Table_0" aria-disabled="true" aria-label="Previous" data-dt-idx="previous" tabindex="-1"><i class="icon-base bx bx-chevron-left scaleX-n1-rtl icon-18px"></i></button>
                                                </li>
                                                <li class="dt-paging-button page-item active">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" aria-current="page" data-dt-idx="0">1</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" data-dt-idx="1">2</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" data-dt-idx="2">3</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" data-dt-idx="3">4</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" data-dt-idx="4">5</button></li>
                                                <li class="dt-paging-button page-item disabled">
                                                    <button class="page-link ellipsis" role="link" type="button" aria-controls="DataTables_Table_0" aria-disabled="true" data-dt-idx="ellipsis" tabindex="-1">…</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link" role="link" type="button" aria-controls="DataTables_Table_0" data-dt-idx="9">10</button></li>
                                                <li class="dt-paging-button page-item">
                                                    <button class="page-link next" role="link" type="button" aria-controls="DataTables_Table_0" aria-label="Next" data-dt-idx="next"><i class="icon-base bx bx-chevron-right scaleX-n1-rtl icon-18px"></i></button>
                                                </li>
                                            </ul>
                                        </nav>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
    </div>


    <div class="row">
        <div class="col-lg-8 mb-4 order-0">
            <div class="card">
                <div class="d-flex align-items-end row">
                    <div class="col-sm-7">
                        <div class="card-body">
                            <h5 class="card-title text-primary">Congratulations John! 🎉</h5>
                            <p class="mb-4">
                                You have done <span class="fw-bold">72%</span> more sales today. Check your new badge in
                        your profile.
                     
                            </p>

                            <a href="javascript:;" class="btn btn-sm btn-primary">View Badges</a>
                        </div>
                    </div>
                    <div class="col-sm-5 text-center text-sm-left">
                        <div class="card-body pb-0 px-0 px-md-4">
                            <img
                                src="../assets/img/illustrations/man-with-laptop-light.png"
                                height="140"
                                alt="View Badge User"
                                data-app-dark-img="illustrations/man-with-laptop-dark.png"
                                data-app-light-img="illustrations/man-with-laptop-light.png" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-lg-4 col-md-4 order-1">
            <div class="row">
                <div class="col-lg-6 col-md-12 col-6 mb-4">
                    <div class="card">
                        <div class="card-body">
                            <div class="card-title d-flex align-items-start justify-content-between">
                                <div class="avatar flex-shrink-0">
                                    <img
                                        src="../assets/img/icons/unicons/chart-success.png"
                                        alt="chart success"
                                        class="rounded" />
                                </div>
                                <div class="dropdown">
                                    <button
                                        class="btn p-0"
                                        type="button"
                                        id="cardOpt3"
                                        data-bs-toggle="dropdown"
                                        aria-haspopup="true"
                                        aria-expanded="false">
                                        <i class="bx bx-dots-vertical-rounded"></i>
                                    </button>
                                    <div class="dropdown-menu dropdown-menu-end" aria-labelledby="cardOpt3">
                                        <a class="dropdown-item" href="javascript:void(0);">View More</a>
                                        <a class="dropdown-item" href="javascript:void(0);">Delete</a>
                                    </div>
                                </div>
                            </div>
                            <span class="fw-semibold d-block mb-1">Profit</span>
                            <h3 class="card-title mb-2">$12,628</h3>
                            <small class="text-success fw-semibold"><i class="bx bx-up-arrow-alt"></i>+72.80%</small>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6 col-md-12 col-6 mb-4">
                    <div class="card">
                        <div class="card-body">
                            <div class="card-title d-flex align-items-start justify-content-between">
                                <div class="avatar flex-shrink-0">
                                    <img
                                        src="../assets/img/icons/unicons/wallet-info.png"
                                        alt="Credit Card"
                                        class="rounded" />
                                </div>
                                <div class="dropdown">
                                    <button
                                        class="btn p-0"
                                        type="button"
                                        id="cardOpt6"
                                        data-bs-toggle="dropdown"
                                        aria-haspopup="true"
                                        aria-expanded="false">
                                        <i class="bx bx-dots-vertical-rounded"></i>
                                    </button>
                                    <div class="dropdown-menu dropdown-menu-end" aria-labelledby="cardOpt6">
                                        <a class="dropdown-item" href="javascript:void(0);">View More</a>
                                        <a class="dropdown-item" href="javascript:void(0);">Delete</a>
                                    </div>
                                </div>
                            </div>
                            <span>Sales</span>
                            <h3 class="card-title text-nowrap mb-1">$4,679</h3>
                            <small class="text-success fw-semibold"><i class="bx bx-up-arrow-alt"></i>+28.42%</small>
                        </div>
                    </div>
                </div>
            </div>
        </div>







        <!-- Total Revenue -->
        <div class="col-12 col-lg-8 order-2 order-md-3 order-lg-2 mb-4">
            <div class="card">
                <div class="row row-bordered g-0">
                    <div class="col-md-8">
                        <h5 class="card-header m-0 me-2 pb-3">Total Revenue</h5>
                        <div id="totalRevenueChart" class="px-2"></div>
                    </div>
                    <div class="col-md-4">
                        <div class="card-body">
                            <div class="text-center">
                                <div class="dropdown">
                                    <button
                                        class="btn btn-sm btn-outline-primary dropdown-toggle"
                                        type="button"
                                        id="growthReportId"
                                        data-bs-toggle="dropdown"
                                        aria-haspopup="true"
                                        aria-expanded="false">
                                        2022
                         
                                    </button>
                                    <div class="dropdown-menu dropdown-menu-end" aria-labelledby="growthReportId">
                                        <a class="dropdown-item" href="javascript:void(0);">2021</a>
                                        <a class="dropdown-item" href="javascript:void(0);">2020</a>
                                        <a class="dropdown-item" href="javascript:void(0);">2019</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div id="growthChart"></div>
                        <div class="text-center fw-semibold pt-3 mb-2">62% Company Growth</div>

                        <div class="d-flex px-xxl-4 px-lg-2 p-4 gap-xxl-3 gap-lg-1 gap-3 justify-content-between">
                            <div class="d-flex">
                                <div class="me-2">
                                    <span class="badge bg-label-primary p-2"><i class="bx bx-dollar text-primary"></i></span>
                                </div>
                                <div class="d-flex flex-column">
                                    <small>2022</small>
                                    <h6 class="mb-0">$32.5k</h6>
                                </div>
                            </div>
                            <div class="d-flex">
                                <div class="me-2">
                                    <span class="badge bg-label-info p-2"><i class="bx bx-wallet text-info"></i></span>
                                </div>
                                <div class="d-flex flex-column">
                                    <small>2021</small>
                                    <h6 class="mb-0">$41.2k</h6>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--/ Total Revenue -->
        <div class="col-12 col-md-8 col-lg-4 order-3 order-md-2">
            <div class="row">
                <div class="col-6 mb-4">
                    <div class="card">
                        <div class="card-body">
                            <div class="card-title d-flex align-items-start justify-content-between">
                                <div class="avatar flex-shrink-0">
                                    <img src="../assets/img/icons/unicons/paypal.png" alt="Credit Card" class="rounded" />
                                </div>
                                <div class="dropdown">
                                    <button
                                        class="btn p-0"
                                        type="button"
                                        id="cardOpt4"
                                        data-bs-toggle="dropdown"
                                        aria-haspopup="true"
                                        aria-expanded="false">
                                        <i class="bx bx-dots-vertical-rounded"></i>
                                    </button>
                                    <div class="dropdown-menu dropdown-menu-end" aria-labelledby="cardOpt4">
                                        <a class="dropdown-item" href="javascript:void(0);">View More</a>
                                        <a class="dropdown-item" href="javascript:void(0);">Delete</a>
                                    </div>
                                </div>
                            </div>
                            <span class="d-block mb-1">Payments</span>
                            <h3 class="card-title text-nowrap mb-2">$2,456</h3>
                            <small class="text-danger fw-semibold"><i class="bx bx-down-arrow-alt"></i>-14.82%</small>
                        </div>
                    </div>
                </div>
                <div class="col-6 mb-4">
                    <div class="card">
                        <div class="card-body">
                            <div class="card-title d-flex align-items-start justify-content-between">
                                <div class="avatar flex-shrink-0">
                                    <img src="../assets/img/icons/unicons/cc-primary.png" alt="Credit Card" class="rounded" />
                                </div>
                                <div class="dropdown">
                                    <button
                                        class="btn p-0"
                                        type="button"
                                        id="cardOpt1"
                                        data-bs-toggle="dropdown"
                                        aria-haspopup="true"
                                        aria-expanded="false">
                                        <i class="bx bx-dots-vertical-rounded"></i>
                                    </button>
                                    <div class="dropdown-menu" aria-labelledby="cardOpt1">
                                        <a class="dropdown-item" href="javascript:void(0);">View More</a>
                                        <a class="dropdown-item" href="javascript:void(0);">Delete</a>
                                    </div>
                                </div>
                            </div>
                            <span class="fw-semibold d-block mb-1">Transactions</span>
                            <h3 class="card-title mb-2">$14,857</h3>
                            <small class="text-success fw-semibold"><i class="bx bx-up-arrow-alt"></i>+28.14%</small>
                        </div>
                    </div>
                </div>
                <!-- </div>
<div class="row"> -->
                <div class="col-12 mb-4">
                    <div class="card">
                        <div class="card-body">
                            <div class="d-flex justify-content-between flex-sm-row flex-column gap-3">
                                <div class="d-flex flex-sm-column flex-row align-items-start justify-content-between">
                                    <div class="card-title">
                                        <h5 class="text-nowrap mb-2">Profile Report</h5>
                                        <span class="badge bg-label-warning rounded-pill">Year 2021</span>
                                    </div>
                                    <div class="mt-sm-auto">
                                        <small class="text-success text-nowrap fw-semibold"><i class="bx bx-chevron-up"></i>68.2%</small>
                                        <h3 class="mb-0">$84,686k</h3>
                                    </div>
                                </div>
                                <div id="profileReportChart"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
