const auditHistories = {
    "boutique-retreats.co.uk": [
        [61, 66, 70, 72, 78, 82],
        [52, 58, 60, 67, 70, 74],
        [48, 52, 57, 61, 64, 68],
        [38, 42, 45, 48, 51, 55]
    ],
    "aspect-holidays.co.uk": [
        [72, 76, 80, 84, 88, 91],
        [45, 49, 53, 56, 60, 63],
        [56, 61, 66, 70, 75, 79],
        [50, 54, 59, 63, 67, 70]
    ]
};

const svgNamespace = "http://www.w3.org/2000/svg";
const chart = document.querySelector("[data-trend-chart]");
const websiteSelector = document.querySelector("#website-select");

if (!chart || !websiteSelector) {
    throw new Error("The home page trend chart or website selector could not be found.");
}

function createSvgElement(name, attributes = {}) {
    const element = document.createElementNS(svgNamespace, name);
    for (const [attribute, value] of Object.entries(attributes)) {
        element.setAttribute(attribute, value);
    }
    return element;
}

function renderTrendChart() {
    const history = auditHistories[websiteSelector.value];
    if (!history) {
        throw new Error(`No monthly trend data is configured for ${websiteSelector.value}.`);
    }

    const scores = [0, 27, 46, 54, 65, 84];
    const today = new Date();
    const months = Array.from({ length: 6 }, (_, index) =>
        new Intl.DateTimeFormat("en", { month: "short" }).format(
            new Date(today.getFullYear(), today.getMonth() - 5 + index, 1)
        )
    );
    const left = 88;
    const right = 700;
    const top = 20;
    const bottom = 235;
    const xFor = (index) => left + index * (right - left) / (scores.length - 1);
    const yFor = (score) => bottom - score * (bottom - top) / 100;

    chart.querySelectorAll(".trend-rendered").forEach((element) => element.remove());

    const grid = createSvgElement("g", { class: "trend-rendered" });
    for (let score = 0; score <= 100; score += 20) {
        const y = yFor(score);
        grid.append(createSvgElement("line", {
            class: "trend-grid-line",
            x1: left,
            x2: right,
            y1: y,
            y2: y
        }));
        const label = createSvgElement("text", {
            class: "trend-axis-label",
            x: left - 12,
            y: y + 4,
            "text-anchor": "end"
        });
        label.textContent = `${score}%`;
        grid.append(label);
    }

    months.forEach((month, index) => {
        const label = createSvgElement("text", {
            class: "trend-axis-label",
            x: xFor(index),
            y: 264,
            "text-anchor": "middle"
        });
        label.textContent = month;
        grid.append(label);
    });

    const xAxisTitle = createSvgElement("text", {
        class: "trend-axis-title",
        x: (left + right) / 2,
        y: 292,
        "text-anchor": "middle"
    });
    xAxisTitle.textContent = "Months";
    grid.append(xAxisTitle);

    const yAxisTitle = createSvgElement("text", {
        class: "trend-axis-title",
        x: 20,
        y: (top + bottom) / 2,
        "text-anchor": "middle",
        transform: `rotate(-90 20 ${(top + bottom) / 2})`
    });
    yAxisTitle.textContent = "Percentages";
    grid.append(yAxisTitle);

    chart.append(grid);

    const averageLine = createSvgElement("g", { class: "trend-rendered" });
    const path = scores
        .map((score, index) => `${index === 0 ? "M" : "L"} ${xFor(index)} ${yFor(score)}`)
        .join(" ");
    averageLine.append(createSvgElement("path", {
        class: "trend-line",
        d: path,
        fill: "none",
        stroke: "#147d83",
        "stroke-width": 3,
        "stroke-linecap": "round",
        "stroke-linejoin": "round"
    }));

    scores.forEach((score, index) => {
        const point = createSvgElement("circle", {
            class: "trend-point",
            cx: xFor(index),
            cy: yFor(score),
            r: 5,
            fill: "#147d83"
        });
        const title = createSvgElement("title");
        title.textContent = `${months[index]} average score: ${score.toFixed(1)}%`;
        point.append(title);
        averageLine.append(point);
    });
    chart.append(averageLine);
    chart.setAttribute("aria-label", `Average score by month for ${websiteSelector.value}`);
}

websiteSelector.addEventListener("change", renderTrendChart);
renderTrendChart();
