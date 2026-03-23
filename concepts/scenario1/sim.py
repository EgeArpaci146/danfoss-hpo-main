import pandas as pd

df = pd.read_excel('data.xlsx')

realdf = df.to_numpy()

def readDataLine(idx):
    dataLine = realdf[idx+2][1:5]
    return {
        "startTime": dataLine[0],
        "endTime": dataLine[1],
        "consumption": dataLine[2],
        "price": dataLine[3]
    }

producers = [
    {
        "name": "OB1",
        "consumption": 690,
        "power": 6,
        "efficiency": 0
    },
    {
        "name": "GB3",
        "consumption": 580,
        "power": 4,
        "efficiency": 1
    },
    {
        "name": "GB1",
        "consumption": 510,
        "power": 3,
        "efficiency": 2
    },
    {
        "name": "GB2",
        "consumption": 540,
        "power": 2,
        "efficiency": 3
    }
]

dataLine = readDataLine(0)
neededMw = dataLine["consumption"]


baseline = producers[0]
inUse = [baseline]
for p in producers[1:]:
    if sum(prod["power"] for prod in inUse) + p["power"] >= neededMw: # im aware that this is absolutely fucked if neededMw > 10
        inUse.append(p)                                               # will fix
        break

def getlastPowerMult(producers):
    diff = sum(p["power"] for p in producers[:-1])
    last = producers[-1]
    return (neededMw - diff) / last["power"]

mult = getlastPowerMult(inUse)
for p in producers[:-1]:
    p["usage"] = 1
producers[-1]["usage"] = mult
brut = dataLine["consumption"] * dataLine["price"]

costs = 0
for p in producers:
    costs += p["consumption"] * p["usage"]
net = brut - costs

# GB1: 170
# GB2: 270
# GB3: 145
# OB1: 115
"""
3, 2, 4, 6



"""
    