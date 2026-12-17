# Practice Lab map

All apps are single-page React views on `https://www.wierachowski.pl`. State lives in the page, so every test starts from the same seed data. The UI language comes from `localStorage.language`, falling back to the browser language; the tests pin it to English.

| Exercise | URL | Elements | What can be checked | Stable locators |
|---|---|---|---|---|
| E-commerce shop | `/practice/ecommerce` | search, category buttons and select, sort select, 8 product cards, cart drawer, checkout form | cart badge, totals, quantity changes, removal, search and sort results, native required-field validation, order banner (shown for 5 s) | `data-testid`: `search-input`, `sort-select`, `product-card-{id}`, `add-to-cart-{id}`, `cart-item-{id}`, `qty-plus-{id}`, `cart-total`, `checkout-*`, `place-order`, `order-success` |
| CRM | `/practice/crm` | add button, search, status filter, contacts table, add/edit form panel | row content, stats (contacts, revenue of customers, active deals), filters, edit, delete | `data-testid`: `add-contact`, `crm-status-filter`, `contacts-table`, `contact-row-{id}`, `edit-contact-{id}`, `delete-contact-{id}`, `form-*` |
| Installment form | `/practice/installment` | 3-step form, live monthly payment and total cost, consents, success screen | step validation messages, annuity at 8.9 % a year, confirmation | `data-testid`: `step-{n}`, `field-{name}`, `consent-{key}`, `next-step`, `submit-application`, `monthly-payment`, `success-screen` |
| Booking | `/practice/booking` | name, email, date, guests, confirm | field errors with `aria-invalid` and `aria-describedby`, form alert, confirmation status | labels (`Full name`, `Email address`, `Preferred date`, `Guests`), roles `alert` and `status` |
| Quality operations | `/practice/quality-operations` | search, status/priority/sort filters, issue list with checkboxes, bulk actions, detail panel, new issue dialog | creation and title validation, detail panel, bulk status change, filters | `data-testid`: `qualityops-*`; checkboxes by accessible name `Select {id}`; labelled fields in the new issue form |
| Generators and validators | `/generators` | generator cards per country, Validators tab | site validators against our own checksum generators | tab role `Validators`, inputs by placeholder |
| QA checklist | `/qa-checklist` (not linked from the Practice Lab section) | type buttons, checkboxes, progress, copy and Markdown export | exported file content | button names, checkbox role |
| Integrations | `/integrations` (not linked) | clients for public APIs (httpbin, randomuser, restcountries and others) | covered at API level against httpbin.org | n/a |

## Observations

- Installment form inputs are re-created on every keystroke (the field component is declared inside the render function), so focus is lost after each character. Typing key by key does not work; Playwright `Fill` and character-by-character typing with refocusing do.
- Installment and checkout fields have visual labels that are not associated with the inputs, product "add to cart" and cart quantity buttons are icon-only without accessible names, and validator inputs have only placeholders.
- The quality operations detail panel and new issue dialog have no `dialog` role and no focus management. The panel's close button sits under the fixed site header, so it cannot be clicked; only a click on the backdrop closes the panel.
- Quality operations: issue rows are buttons that contain checkboxes (axe `nested-interactive`) and the status, priority and sort selects have no accessible name (axe `select-name`).
- The QA checklist page has no `main` landmark.
- The whole site uses `scroll-behavior: smooth` under a fixed 72 px header, which makes WebDriver's own scroll-then-click land on the header or outside the viewport.
- Booking compares the chosen date with the UTC date, so around midnight local time "today" can be rejected or accepted differently than the user expects. Its form-level alert always says "Choose a date and at least one guest", even when only the name is invalid.
- New quality issues get ids from `1043 + number of issues`, so the first new issue is `QO-1049` and numbers are skipped.
- The checkout form accepts any non-empty card number, expiry and CVV.
