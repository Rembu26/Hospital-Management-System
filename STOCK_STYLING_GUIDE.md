# Stock Subsystem - Unified Styling Guide

## Overview
This document describes the unified color scheme and design patterns applied across all Stock subsystem pages to ensure consistency and professional appearance.

## Color Scheme

### Page Headers
```css
background: linear-gradient(135deg, #2c3e50 0%, #34495e 100%);
color: white;
padding: 2rem;
border-radius: 12px;
box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
```

### Status Cards & Badges

#### Pending Status
- **Background**: `linear-gradient(135deg, #fff3cd 0%, #fff9e6 100%)`
- **Border**: `#ffc107` (left border, 4px)
- **Icon**: `bi-clock-history`
- **Use**: Pending requests, awaiting action items

#### Approved/Success Status
- **Background**: `linear-gradient(135deg, #d1e7dd 0%, #e8f5e9 100%)`
- **Border**: `#28a745` (left border, 4px)
- **Icon**: `bi-check-circle-fill`
- **Use**: Approved requests, successful operations

#### Rejected/Danger Status
- **Background**: `linear-gradient(135deg, #f8d7da 0%, #fde2e4 100%)`
- **Border**: `#dc3545` (left border, 4px)
- **Icon**: `bi-x-circle-fill`
- **Use**: Rejected requests, error states

#### Processed/Info Status
- **Background**: `linear-gradient(135deg, #cfe2ff 0%, #e7f1ff 100%)`
- **Border**: `#0d6efd` (left border, 4px)
- **Icon**: `bi-calendar-check`
- **Use**: Processed items, informational states

### Table Headers
```css
class="table-success"
/* Green header with Bootstrap's table-success class */
```

### Buttons

#### Primary Action Button (Add, Submit)
```css
background: linear-gradient(135deg, #28a745 0%, #1e7e34 100%);
border: none;
color: white;
transition: transform 0.2s;
```
**Hover Effect**:
```css
transform: translateY(-2px);
box-shadow: 0 4px 8px rgba(40, 167, 69, 0.3);
```

#### Secondary Action Button (View, Toggle)
```css
background: linear-gradient(135deg, #0d6efd 0%, #0257d5 100%);
border: none;
color: white;
transition: transform 0.2s;
```
**Hover Effect**:
```css
transform: translateY(-2px);
box-shadow: 0 4px 8px rgba(13, 110, 253, 0.3);
```

## Component Patterns

### Stat Cards
```html
<div class="stat-card [status-class]">
    <h6>Card Title</h6>
    <div class="stat-value">
        <i class="bi bi-[icon] text-[color] me-2"></i>
        [Value]
    </div>
</div>
```

**CSS**:
```css
.stat-card {
    border-radius: 10px;
    padding: 1.5rem;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
    transition: transform 0.2s, box-shadow 0.2s;
    border-left: 4px solid;
}

.stat-card:hover {
    transform: translateY(-5px);
    box-shadow: 0 8px 15px rgba(0, 0, 0, 0.15);
}
```

### Page Header Pattern
```html
<div class="page-header">
    <div class="d-flex justify-content-between align-items-center">
        <div>
            <h2 class="fw-bold mb-2">
                <i class="bi bi-[icon] me-2"></i>
                Page Title
            </h2>
            <p class="mb-0 opacity-75">Page description</p>
        </div>
        <a asp-action="Index" class="btn back-btn">
            <i class="bi bi-arrow-left me-2"></i>
            Back to List
        </a>
    </div>
</div>
```

### Card with Header Pattern
```html
<div class="card [card-class]">
    <div class="card-header bg-light py-3">
        <h5 class="mb-0 fw-semibold">
            <i class="bi bi-[icon] me-2"></i>
            Section Title
        </h5>
    </div>
    <div class="card-body">
        <!-- Content -->
    </div>
</div>
```

### Table Pattern
```html
<div class="table-responsive">
    <table class="table table-hover table-striped mb-0 align-middle">
        <thead class="table-success">
            <tr class="fw-bold">
                <th>
                    <i class="bi bi-[icon] me-1"></i>
                    Column Name
                </th>
            </tr>
        </thead>
        <tbody>
            <!-- Rows -->
        </tbody>
    </table>
</div>
```

## Icons Reference

### Common Icons Used
- **Box/Item**: `bi-box-seam`, `bi-box-seam-fill`
- **Hospital/Ward**: `bi-hospital`, `bi-hospital-fill`
- **Medication**: `bi-capsule`, `bi-capsule-pill`
- **Calendar/Date**: `bi-calendar-event`, `bi-calendar-check`
- **Status - Success**: `bi-check-circle-fill`
- **Status - Warning**: `bi-exclamation-triangle`
- **Status - Error**: `bi-x-circle-fill`
- **Status - Pending**: `bi-clock-history`
- **Actions - Edit**: `bi-pencil`, `bi-pencil-square`
- **Actions - Delete**: `bi-trash`
- **Actions - View**: `bi-eye`
- **Actions - Add**: `bi-plus-circle`, `bi-plus-circle-fill`
- **Numbers**: `bi-hash`
- **Settings**: `bi-gear-fill`

## Pages Updated

### Stock Request
- **Index**: Stat cards, table-success header, search, approve/reject modals
- **Details**: Gradient header, status badges, info card, items table
- **Create**: Form styling, gradient buttons

### Stock Take
- **Index**: Gradient header, date/ward section, dynamic table with gradient buttons

### Ward Consumables
- **Index**: Assignment form, collapsible ward tables, gradient buttons

### Ward Medications
- **Index**: Assignment form, collapsible ward tables, consistent styling

### Stock Alerts
- **Index**: Original design that established the color scheme

## Implementation Notes

1. **Consistency**: Always use the same gradient patterns and colors for similar elements
2. **Icons**: Include Bootstrap Icons throughout for visual consistency
3. **Hover Effects**: Apply subtle hover animations (translateY, box-shadow)
4. **Spacing**: Use Bootstrap spacing utilities (mb-2, me-2, py-3, etc.)
5. **Borders**: Left-colored borders (4px) on stat cards for status indication
6. **Shadows**: Consistent box-shadow values for depth
7. **Transitions**: Add smooth transitions for interactive elements

## Future Considerations

- Consider extracting common styles to a shared CSS file
- Maintain this color scheme for new Stock subsystem features
- Apply similar patterns to other subsystem modules for overall consistency
- Keep accessibility in mind (contrast ratios, keyboard navigation)

---

**Last Updated**: 2025-10-31
**Applied By**: Claude Code
**Version**: 1.0
