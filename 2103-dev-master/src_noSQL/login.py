from flask import session
from flask_pymongo import PyMongo
from bson.objectid import ObjectId
import math
import datetime
from datetime import date
import re

def validateUser(mongo, bcrypt, username, password):
    # Check if account exists in DB
    # Fetch result
    accounts = mongo.db.customers.find({"cust_email": username})
    for account in accounts:
        if account and bcrypt.check_password_hash(account['cust_password'].encode('utf-8'), password.encode('utf-8')):
            session["user"] = account['cust_email']
            session["user_id"] = str(account['_id'])
            session['loggedin'] = True
            return True
        else:
            return False


def registerUser(mongo, userData, profileData):
    # Check if account exists in DB
    account = mongo.db.customers.find_one({"cust_email": userData[0]})

    if account:
        return False
    else:
        profileDic = {
            "first_name": profileData[0],
            "last_name": profileData[1],
            "dob": profileData[2],
            "address": profileData[3],
            "postal_code": profileData[4],
            "contact_no": profileData[5],
            "_id": ObjectId()
        }

        registerdict = {
            "cust_email": userData[0], "cust_password": userData[1],
            "profile": profileDic,
            "reviews": [],
            "reservations": [],
            "res_history": []
        }
        mongo.db.customers.insert_one(registerdict)
        return True


def updateProfile(mongo, profileData):
    userID = ObjectId(session["user_id"])

    updateDict = {
        "profile.first_name": profileData[0],
        "profile.last_name": profileData[1],
        "profile.dob": profileData[2],
        "profile.address": profileData[3],
        "profile.postal_code": profileData[4],
        "profile.contact_no": profileData[5]
    }

    mongo.db.customers.update_one({"_id": userID}, {"$set": updateDict})
    return True


def getUserProfile(mongo):
    userID = ObjectId(session["user_id"])
    account = mongo.db.customers.find_one({"_id": userID})

    if account:
        session["profile_id"] = str(account["profile"]['_id'])
        return account['profile']
    else:
        return False

def moveToHistory(mongo, userID):
    data = mongo.db.customers.aggregate([
        {"$unwind": "$reservations"},
        {"$project": {
            "res_id": "$reservations._id",
            "hotel_id": "$reservations.hotel_id",
            "bsd": "$reservations.start_date",
            "bed": "$reservations.end_date",
            "res_date": "$reservations.reservation_date",
            "pax": "$reservations.pax",
            "room_ids": "$reservations.room_ids",
            "price" : "$reservations.price"

        }}
    ])
    
    toHist = []
    for d in data:
        
        print(d['res_id'])
        end = datetime.datetime.strptime(
        d['bed'][0:10],  "%Y-%m-%d").date()

        today = date.today()

        if(today>end):
            print(d['bed'])
            mongo.db.customers.update({'_id': ObjectId(userID)},                                       {
                '$push': {
                    "res_history": {
                        "_id": ObjectId(),
                        "reservation_id": ObjectId(d['res_id']),
                        "start_date": d['bsd'],
                        'end_date': d['bed'],
                        'reservation_date': d['res_date'],
                        'pax': d['pax'],
                        'price': d['price'],
                        'hotel_id': d['hotel_id'],
                        'room_ids': d['room_ids']
                    }
                }
            })
            mongo.db.customers.update({'_id': ObjectId(userID)}, 
                {'$pull': {'reservations': {'_id' : ObjectId(d['res_id'])}}})
    return toHist
