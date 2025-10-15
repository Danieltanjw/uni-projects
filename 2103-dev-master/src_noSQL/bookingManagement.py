from flask import session
from bson.objectid import ObjectId
import math
import datetime
import re
import pprint


def getListOfUpcomingBooking(mongo, userID):
    # Check if account exists in DB
    booking = []
    for data in mongo.db.customers.find_one({"_id": ObjectId(userID)})['reservations']:
        reservations = data
        reservations.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['hotel_id'])}, {"hotel_name": 1, "_id": 0}))
        booking.append(reservations)
    return booking


def retrieveRecentAmtSpent(mongo, userID):
    data = mongo.db.customers.aggregate([
        {"$match": {"_id": ObjectId(userID)}},
        {"$unwind": "$res_history"},
        {"$group": {"_id": "$res_history.hotel_id",
                    "tsum": {"$sum": "$res_history.price"}}},
        {"$limit": 5},
        {"$project": {
            "hotel_id": "$res_history.hotel_id",
            "price": "$tsum"
        }}
    ])
    amtSpent = []
    for d in data:
        ht = (mongo.db.hotels.find_one({
            "_id": d['_id']
        }, {
            'hotel_name': 1
        }))
        hotel_name = re.sub(
            r'\W+', ' ', ' '.join(ht['hotel_name'].split()[:2]))
        d['hotel_name'] = hotel_name
        amtSpent.append(d)
    return amtSpent


def retrieveRecentDurationOfStay(mongo, userID):
    data = mongo.db.customers.aggregate([
        {"$match": {"_id": ObjectId(userID)}},
        {"$unwind": "$res_history"},
        {"$sort": {'res_history.end_date': -1}},
        {"$limit": 5},
        {"$project": {
            "hotel_id": "$res_history.hotel_id",
            "bsd": "$res_history.start_date",
            "bed": "$res_history.end_date"
        }}
    ])
    durationOfStay = []
    for d in data:
        start = datetime.datetime.strptime(d['bsd'][0:10], "%Y-%m-%d").date()
        end = datetime.datetime.strptime(d['bed'][0:10],  "%Y-%m-%d").date()
        datediff = str(end-start)

        print(datediff[0:1])
        ht = (mongo.db.hotels.find_one({
            "_id": d['hotel_id']
        }, {
            'hotel_name': 1
        }))
        hotel_name = re.sub(
            r'\W+', ' ', ' '.join(ht['hotel_name'].split()[:2]))
        d['hotel_name'] = hotel_name
        d['datedifference'] = int(datediff[0:2])
        durationOfStay.append(d)
    return durationOfStay


def retrieveUserMostBookedHotels(mongo, userID):
    data = mongo.db.customers.aggregate([
        {"$match": {"_id": ObjectId(userID)}},
        {"$unwind": "$res_history"},
        {"$group": {"_id": "$res_history.hotel_id",
                    "hcount": {"$sum": 1}}},
        {'$sort': {'hcount': -1}},
        {"$limit": 5},
        {"$project": {
            "hotel_id": "$res_history.hotel_id",
            "hcount": "$hcount"
        }}
    ])
    mostbookedhotels = []
    for d in data:
        ht = (mongo.db.hotels.find_one({
            "_id": d['_id']
        }, {
            'hotel_name': 1
        }))
        hotel_name = re.sub(
            r'\W+', ' ', ' '.join(ht['hotel_name'].split()[:2]))
        d['hotel_name'] = hotel_name
        mostbookedhotels.append(d)
    return mostbookedhotels


def retrieveTop5HighestRatingHotels(mongo):
    ratings = []
    for data in mongo.db.customers.aggregate([
            {"$unwind": "$reviews"},
        {"$group": {
            "_id": "$reviews.hotel_id", "ratings": {"$avg": "$reviews.rev_rating"}}},
            {'$sort': {'ratings': -1}},
            {"$limit": 5},
    ]):
        rating = data
        data['averagerating'] = round((data['ratings']), 2)
        # rating.update(mongo.db.hotels.find_one(
        #     {"_id": ObjectId(data['_id'])}, {"hotel_name": 1, "_id": 0}))
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_name": 1, "_id": 0}))
        rating['hotel_name'] = rating['hotel_name']
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_addr": 1, "_id": 0}))
        rating['hotel_addr'] = rating['hotel_addr']
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_email": 1, "_id": 0}))
        rating['hotel_email'] = rating['hotel_email']
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_contact": 1, "_id": 0}))
        rating['hotel_contact'] = rating['hotel_contact']
        rating.update(mongo.db.hotels.find_one(
            {"_id": ObjectId(data['_id'])}, {"hotel_image": 1, "_id": 0}))
        rating['hotel_image'] = rating['hotel_image']

        ratings.append(rating)
    return ratings
